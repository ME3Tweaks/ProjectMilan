using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Pathing;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.Unreal.ObjectInfo;
using Newtonsoft.Json.Linq;
using ProjectMilan;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Redemption.Levels.MapPack
{
    /// <summary>
    /// Applies a manifest's edits to the copied levels
    /// </summary>
    internal static class ManifestLevelEdits
    {
        /// <summary>
        /// Applies the edits for one copied level. Applies in order of properties, transforms, deletions, added meshes, added lights
        /// </summary>
        /// <param name="sourceName">LE3 package the level was copied from</param>
        /// <param name="streamedName">Name the level is copied and streamed as</param>
        public static void Apply(MapManifest manifest, string sourceName, string streamedName, string packagePath, string logCategory)
        {
            var propertyEdits = For(manifest.PropertyEdits, sourceName, streamedName);
            var transformEdits = For(manifest.TransformEdits, sourceName, streamedName);
            var deletions = For(manifest.Deletions, sourceName, streamedName);
            var addedMeshes = For(manifest.AddedStaticMeshes, sourceName, streamedName);
            var addedLights = For(manifest.AddedLights, sourceName, streamedName);
            if (propertyEdits.Count == 0 && transformEdits.Count == 0 && deletions.Count == 0 && addedMeshes.Count == 0 && addedLights.Count == 0)
            {
                return;
            }

            using var package = MEPackageHandler.OpenMEPackage(packagePath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            ExportEntry FindTarget(LevelObjectEdit edit) => package.FindExport(edit.Export) ?? throw new InvalidDataException($"{manifest.MasterPackage}: edit target {edit.Export} not found in {streamedName} (from {sourceName})");

            foreach (var edit in propertyEdits)
            {
                ApplyProperties(FindTarget(edit), edit);
            }

            foreach (var edit in transformEdits)
            {
                ApplyTransform(FindTarget(edit), edit);
            }

            // Resolve every target first as trashing renames entries
            foreach (var (deletion, export) in deletions.Select(x => (x, FindTarget(x))).ToList())
            {
                Delete(export, deletion);
            }

            if (addedMeshes.Count > 0)
            {
                var added = addedMeshes.Select(x => AddStaticMesh(package, x, logCategory)).ToList();
                using var cache = TieredPackageCache.GetGlobalPackageCache(MEGame.LE3, debugName: $"ManifestLevelEdits {streamedName}");
                LevelTools.CalculateTextureToInstancesMap(package, cache, added);
            }

            foreach (var light in addedLights)
            {
                AddLight(package, light, logCategory);
            }

            package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            MilanLog.Information($"  Applied {propertyEdits.Count} property edit(s), {transformEdits.Count} transform edit(s), {deletions.Count} deletion(s), {addedMeshes.Count} added mesh(es), {addedLights.Count} added light(s) to {streamedName}", customPrefix: logCategory);
        }

        /// <summary>
        /// Warns about edits for levels this map doesn't copy
        /// </summary>
        public static void WarnUnmatched(MapManifest manifest, IEnumerable<SublevelMapping> copiedLevels, string logCategory)
        {
            var levels = copiedLevels.ToList();
            IEnumerable<LevelEdit> allEdits = [.. manifest.PropertyEdits, .. manifest.TransformEdits, .. manifest.Deletions, .. manifest.AddedStaticMeshes, .. manifest.AddedLights];
            foreach (var edit in allEdits.Where(x => !levels.Any(l => IsFor(x, l.Source, l.Name))))
            {
                var target = edit switch
                {
                    LevelObjectEdit objectEdit => objectEdit.Export,
                    AddedStaticMesh mesh => $"added {mesh.StaticMesh ?? mesh.Template}",
                    AddedLight light => $"added {light.Class} {light.Name}",
                    _ => edit.GetType().Name
                };
                MilanLog.Warning($"  Edit for {edit.Level} ({target}) not applied: {edit.Level} isn't a copied level", customPrefix: logCategory);
            }
        }

        /// <summary>
        /// Returns a list of edits for the given source name/stream named
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="edits"></param>
        /// <param name="sourceName"></param>
        /// <param name="streamedName"></param>
        /// <returns></returns>
        private static List<T> For<T>(IEnumerable<T> edits, string sourceName, string streamedName) where T : LevelEdit => edits.Where(x => IsFor(x, sourceName, streamedName)).ToList();

        private static bool IsFor(LevelEdit edit, string sourceName, string streamedName) => edit.Level.Equals(sourceName, StringComparison.OrdinalIgnoreCase) || edit.Level.Equals(streamedName, StringComparison.OrdinalIgnoreCase);

        #region Properties

        private static void ApplyProperties(ExportEntry export, PropertyEdit edit) => ApplyProperties(export, edit.Properties, $"Property edit {edit.Export}");

        /// <param name="context">
        /// Error message prefix
        /// </param>
        internal static void ApplyProperties(ExportEntry export, Dictionary<string, object?> values, string context)
        {
            var properties = export.GetProperties();
            foreach (var (name, value) in values)
            {
                properties.AddOrReplaceProp(CreateProperty(export, export.ClassName, properties.GetProp<Property>(NameReference.FromInstancedString(name)), name, value, context));
            }
            export.WriteProperties(properties);
        }

        /// <summary>
        /// Type comes from the existing property, then the class/struct definition, then the JSON value.
        /// Object values are instanced full paths in the same package, null or "" is None.
        /// Struct values are JSON objects of the members to set.
        /// </summary>
        /// <param name="containerName">Class or struct that declares the property</param>
        private static Property CreateProperty(ExportEntry export, string containerName, Property? existing, string name, object? value, string context)
        {
            if (value is JValue jValue)
            {
                value = jValue.Value; // Struct members arrive as JTokens
            }

            var game = export.Game;
            var propName = NameReference.FromInstancedString(name); // A plain string never splits off a _N instance number
            (PropertyType type, string? reference) = existing switch
            {
                EnumProperty enumProp => (PropertyType.ByteProperty, enumProp.EnumType.Instanced),
                StructProperty structProp => (PropertyType.StructProperty, structProp.StructType),
                not null => (existing.PropType, null),
                null => GlobalUnrealObjectInfo.GetPropertyInfo(game, propName, containerName, containingExport: export) is { } info
                    ? (info.Type, info.Reference)
                    : (InferType(value, name, context), null)
            };

            return type switch
            {
                PropertyType.BoolProperty => new BoolProperty(Convert.ToBoolean(value), propName),
                PropertyType.IntProperty => new IntProperty(Convert.ToInt32(value), propName),
                PropertyType.FloatProperty => new FloatProperty(Convert.ToSingle(value), propName),
                PropertyType.NameProperty => new NameProperty(NameReference.FromInstancedString(Convert.ToString(value) ?? "None"), propName),
                PropertyType.StrProperty => new StrProperty(Convert.ToString(value), propName),
                PropertyType.ByteProperty when reference != null => new EnumProperty(Convert.ToString(value), reference, game, propName),
                PropertyType.ObjectProperty => new ObjectProperty(ResolveObject(export.FileRef, Convert.ToString(value), name, context), propName),
                PropertyType.StructProperty when reference != null => CreateStruct(export, existing as StructProperty, reference, propName, value, context),
                _ => throw new InvalidDataException($"{context}.{name}: {type} isn't supported")
            };
        }

        /// <summary>
        /// Sets the given members on the existing struct
        /// </summary>
        private static StructProperty CreateStruct(ExportEntry export, StructProperty? existing, string structType, NameReference name, object? value, string context)
        {
            if (value is not JObject members)
            {
                throw new InvalidDataException($"{context}.{name}: a {structType} value must be a JSON object of its members");
            }

            var isImmutable = GlobalUnrealObjectInfo.IsImmutable(structType, export.Game);
            var properties = existing?.Properties ?? (isImmutable ? GlobalUnrealObjectInfo.getDefaultStructValue(export.Game, structType, true, export.FileRef) : new PropertyCollection());
            foreach (var (memberName, memberValue) in members)
            {
                properties.AddOrReplaceProp(CreateProperty(export, structType, properties.GetProp<Property>(NameReference.FromInstancedString(memberName)), memberName, memberValue, $"{context}.{name}"));
            }
            return new StructProperty(structType, properties, name, isImmutable);
        }

        private static PropertyType InferType(object? value, string name, string context) => value switch
        {
            bool => PropertyType.BoolProperty,
            long or int => PropertyType.IntProperty,
            double or float => PropertyType.FloatProperty,
            _ => throw new InvalidDataException($"{context}.{name}: can't infer a property type for {value ?? "null"}")
        };

        private static int ResolveObject(IMEPackage package, string? path, string name, string context)
        {
            if (string.IsNullOrEmpty(path))
            {
                return 0;
            }

            return package.FindEntry(path)?.UIndex ?? throw new InvalidDataException($"{context}.{name}: object {path} not found in {package.FileNameNoExtension}");
        }

        #endregion

        #region Added meshes

        /// <summary>
        /// Clones the template component into the collection actor and places it
        /// </summary>
        /// <returns>The new component</returns>
        private static ExportEntry AddStaticMesh(IMEPackage package, AddedStaticMesh add, string logCategory)
        {
            var context = $"Added mesh {add.StaticMesh ?? add.Template} in {add.Level}";
            if (add.Template == null && add.StaticMesh == null)
            {
                throw new InvalidDataException($"Added mesh in {add.Level}: set Template or StaticMesh");
            }

            var mesh = add.StaticMesh == null ? null : package.FindEntry(add.StaticMesh) ?? DonateMesh(package, add.StaticMesh, context, logCategory);

            var template = add.Template != null
                ? package.FindExport(add.Template) ?? throw new InvalidDataException($"{context}: template {add.Template} not found")
                : package.Exports.FirstOrDefault(x => x.ClassName == "StaticMeshComponent"
                                                      && x.Parent is ExportEntry { ClassName: "StaticMeshCollectionActor" }
                                                      && x.GetProperty<ObjectProperty>("StaticMesh")?.Value == mesh!.UIndex)
                  ?? throw new InvalidDataException($"{context}: no collection component in the level uses {add.StaticMesh}; set Template");
            if (template.ClassName != "StaticMeshComponent")
            {
                throw new InvalidDataException($"{context}: template {template.InstancedFullPath} is a {template.ClassName}, not a StaticMeshComponent");
            }

            var collectionExport = add.CollectionActor != null
                ? package.FindExport(add.CollectionActor) ?? throw new InvalidDataException($"{context}: collection actor {add.CollectionActor} not found")
                : template.Parent is ExportEntry { ClassName: "StaticMeshCollectionActor" } templateCollection
                    ? templateCollection
                    : package.Exports.FirstOrDefault(x => x.ClassName == "StaticMeshCollectionActor" && x.Parent?.InstancedFullPath == "TheWorld.PersistentLevel")
                      ?? throw new InvalidDataException($"{context}: level has no StaticMeshCollectionActor; set CollectionActor");
            if (ObjectBinary.From(collectionExport) is not StaticMeshCollectionActor collection)
            {
                throw new InvalidDataException($"{context}: {collectionExport.InstancedFullPath} isn't a StaticMeshCollectionActor");
            }

            var component = EntryCloner.CloneEntry(template, newParentUIndex: collectionExport.UIndex);
            var properties = component.GetProperties();
            if (mesh != null && properties.GetProp<ObjectProperty>("StaticMesh")?.Value != mesh.UIndex)
            {
                properties.AddOrReplaceProp(new ObjectProperty(mesh, "StaticMesh"));
                properties.RemoveNamedProperty("Materials"); // Template's overrides are for its own mesh
            }
            if (add.Scale3D != null)
            {
                properties.AddOrReplaceProp(CommonStructs.Vector3Prop(ToVector(add.Scale3D), "Scale3D"));
            }
            if (add.DynamicLighting)
            {
                properties.RemoveNamedProperty("IrrelevantLights"); // Lights skipped by the template's bake would stay off
            }
            component.WriteProperties(properties);

            if (add.DynamicLighting)
            {
                var binary = ObjectBinary.From<StaticMeshComponent>(component);
                foreach (var lod in binary.LODData)
                {
                    lod.LightMap = new LightMap { LightMapType = ELightMapType.LMT_None };
                    lod.ShadowMaps = [];
                    lod.ShadowVertexBuffers = [];
                }
                component.WriteBinary(binary);
            }

            ApplyProperties(component, add.Properties, context);

            var collectionProperties = collectionExport.GetProperties();
            collectionProperties.GetProp<ArrayProperty<ObjectProperty>>(collection.ComponentPropName).Add(new ObjectProperty(component));
            collection.LocalToWorldTransforms.Add(ActorUtils.ComposeLocalToWorld(
                ToVector(add.Location),
                add.Rotation is { } r ? new Rotator(r.Pitch, r.Yaw, r.Roll) : new Rotator(0, 0, 0),
                add.DrawScale3D != null ? ToVector(add.DrawScale3D) : Vector3.One));
            collectionExport.WriteProperties(collectionProperties);
            collectionExport.WriteBinary(collection);

            MilanLog.Information($"    Added {component.InstancedFullPath} ({component.GetProperty<ObjectProperty>("StaticMesh")?.ResolveToEntry(package)?.InstancedFullPath}) from {template.ObjectName}", customPrefix: logCategory);
            return component;
        }

        /// <summary>
        /// Ports a mesh into the level from the LE3 package the object DB lists for it
        /// </summary>
        private static IEntry DonateMesh(IMEPackage package, string ifp, string context, string logCategory)
        {
            MilanLog.Information($"    Porting {ifp} into {package.FileNameNoExtension}", customPrefix: logCategory);
            var mesh = MilanShared.MissingObjectResolver(package, ifp, "StaticMesh") ?? throw new InvalidDataException($"{context}: {ifp} isn't in the level or the LE3 object DB");
            if (!mesh.ClassName.Equals("StaticMesh", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException($"{context}: {ifp} is a {mesh.ClassName}, not a StaticMesh");
            }
            return mesh;
        }

        #endregion

        #region Added lights
        /// <summary>
        /// Light classes we can add
        /// </summary>
        private static readonly string[] LightClasses = ["SpotLight", "PointLight", "DirectionalLight", "SkyLight"];

        /// <summary>
        /// Makes a light actor of <see cref="AddedLight.Class"/> and its component, as instances of its class's default object and that object's light
        /// component (so the game instances the component by its template name), and puts the actor in the level's actor list
        /// </summary>
        /// <returns>The new actor</returns>
        private static ExportEntry AddLight(IMEPackage package, AddedLight add, string logCategory)
        {
            var className = add.Class;
            var context = $"Added {className} in {add.Level}";
            var kind = LightClasses.FirstOrDefault(k => GlobalUnrealObjectInfo.IsA(className, k, package.Game)) ?? throw new InvalidDataException($"{context}: {className} isn't an Engine point, spot, directional or sky light class");
            var level = package.FindExport("TheWorld.PersistentLevel") ?? throw new InvalidDataException($"{context}: the package has no PersistentLevel");

            string identity = $"{add.Level}:{className}:{add.Location.X:R},{add.Location.Y:R},{add.Location.Z:R}".ToLowerInvariant();
            string name = add.Name ?? $"Milan{className}_{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity)))[..16]}";
            if (package.FindExport($"{level.InstancedFullPath}.{name}") != null)
            {
                throw new InvalidDataException($"{context}: the level already has {name}; give it another Name");
            }

            var actorClass = package.GetEntryOrAddImport($"Engine.{className}", "Class");
            var componentClass = package.GetEntryOrAddImport($"Engine.{kind}Component", "Class");
            var actorArchetype = package.GetEntryOrAddImport($"Engine.Default__{className}", className, "Engine");
            var componentArchetype = package.GetEntryOrAddImport($"Engine.Default__{className}.{kind}Component0", $"{kind}Component", "Engine");

            var actor = new ExportEntry(package, level, name, EntryImporter.CreateStack(package.Game, actorClass.UIndex))
            {
                Class = actorClass,
                Archetype = actorArchetype
            };
            actor.ObjectFlags |= UnrealFlags.EObjectFlags.HasStack;
            package.AddExport(actor);
            var component = new ExportEntry(package, actor, $"{kind}Component0", new byte[8])
            {
                Class = componentClass,
                Archetype = componentArchetype
            };
            package.AddExport(component);

            var actorProperties = new PropertyCollection
            {
                new ObjectProperty(component, "LightComponent"),
                new NameProperty(className, "Tag"),
                CommonStructs.Vector3Prop(ToVector(add.Location), "Location")
            };
            if (add.Rotation is { } r)
            {
                actorProperties.Add(CommonStructs.RotatorProp(r.Pitch, r.Yaw, r.Roll, "Rotation"));
            }
            actor.WriteProperties(actorProperties);

            var properties = new PropertyCollection();
            void Float(float? value, string property)
            {
                if (value is { } v) properties.Add(new FloatProperty(v, property));
            }
            Float(add.Radius, "Radius");
            Float(add.Brightness, "Brightness");
            Float(add.FalloffExponent, "FalloffExponent");
            Float(add.InnerConeAngle, "InnerConeAngle");
            Float(add.OuterConeAngle, "OuterConeAngle");
            if (add.LightColor is { } color)
            {
                properties.Add(CommonStructs.ColorProp(System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B), "LightColor"));
            }
            if (add.LightSourceRadius is { } sourceRadius)
            {
                if (kind is not ("PointLight" or "SpotLight"))
                {
                    throw new InvalidDataException($"{context}: LightSourceRadius is for point and spot lights");
                }
                properties.Add(GenerateStructProperty(package, "LightmassPointLightSettings", "LightmassSettings", [new FloatProperty(sourceRadius, "LightSourceRadius")]));
            }
            if (add.LightingChannels is { Count: > 0 } channels)
            {
                properties.Add(GenerateStructProperty(package, "LightingChannelContainer", "LightingChannels", channels.Select(x => new BoolProperty(x.Value, x.Key))));
            }
            properties.Add(new BoolProperty(false, "bHasLightEverBeenBuiltIntoLightMap"));
            properties.Add(CommonStructs.GuidProp(StableGuid(identity + ":light"), "LightGuid"));
            properties.Add(CommonStructs.GuidProp(StableGuid(identity + ":lightmap"), "LightmapGuid"));
            component.WritePropertiesAndBinary(properties, LightComponent.Create());
            ApplyProperties(component, add.Properties, context);

            package.AddToLevelActorsIfNotThere(actor);
            MilanLog.Information($"    Added {actor.InstancedFullPath} at {add.Location.X}, {add.Location.Y}, {add.Location.Z}", customPrefix: logCategory);
            return actor;
        }

        /// <summary>
        /// Generates a struct property with the given values. If it's immutable, it pulls the whole set, otherwise it just uses the given values.
        /// </summary>
        private static StructProperty GenerateStructProperty(IMEPackage package, string structType, string name, IEnumerable<Property> values)
        {
            bool immutable = GlobalUnrealObjectInfo.IsImmutable(structType, package.Game);
            var fields = immutable ? GlobalUnrealObjectInfo.getDefaultStructValue(package.Game, structType, true, package) ?? [] : [];
            foreach (var value in values)
            {
                fields.AddOrReplaceProp(value);
            }
            return new StructProperty(structType, fields, name, immutable);
        }

        private static Guid StableGuid(string identity) => new(SHA256.HashData(Encoding.UTF8.GetBytes(identity)).AsSpan(0, 16));

        #endregion

        #region Transforms

        /// <summary>
        /// Collection components: rewrites the collection actor's matrix. Actors: writes Location/Rotation/DrawScale3D.
        /// </summary>
        private static void ApplyTransform(ExportEntry export, TransformEdit edit)
        {
            if (edit.Location == null && edit.Rotation == null && edit.DrawScale3D == null)
            {
                throw new InvalidDataException($"Transform edit {edit.Export}: no Location, Rotation or DrawScale3D set");
            }

            if (StaticCollectionActor.TryGetStaticCollectionActorAndIndex(export, out var collection, out var index))
            {
                var matrix = collection.LocalToWorldTransforms[index];
                if (edit.Rotation == null && edit.DrawScale3D == null)
                {
                    // Translation only
                    matrix.Translation = ToVector(edit.Location!);
                    collection.LocalToWorldTransforms[index] = matrix;
                }
                else
                {
                    var (translation, scale, rotation) = matrix.UnrealDecompose();
                    collection.UpdateTransformationForIndex(index,
                        edit.Location != null ? ToVector(edit.Location) : translation,
                        edit.DrawScale3D != null ? ToVector(edit.DrawScale3D) : scale,
                        edit.Rotation != null ? new Rotator(edit.Rotation.Pitch, edit.Rotation.Yaw, edit.Rotation.Roll) : rotation);
                }
                ((ExportEntry)export.Parent).WriteBinary(collection);
                return;
            }

            if (!export.IsA("Actor"))
            {
                throw new InvalidDataException($"Transform edit {edit.Export}: {export.ClassName} isn't an actor or a collection component");
            }

            var properties = export.GetProperties();
            if (edit.Location != null)
            {
                properties.AddOrReplaceProp(CommonStructs.Vector3Prop(ToVector(edit.Location), "Location"));
            }
            if (edit.Rotation != null)
            {
                properties.AddOrReplaceProp(CommonStructs.RotatorProp(edit.Rotation.Pitch, edit.Rotation.Yaw, edit.Rotation.Roll, "Rotation"));
            }
            if (edit.DrawScale3D != null)
            {
                properties.AddOrReplaceProp(CommonStructs.Vector3Prop(ToVector(edit.DrawScale3D), "DrawScale3D"));
            }
            export.WriteProperties(properties);
        }

        private static Vector3 ToVector(VectorDto v) => new(v.X, v.Y, v.Z);

        #endregion

        #region Deletions

        /// <summary>
        /// Unlinks the object from its collection actor or the level's actor list, then trashes it and its subobjects.
        /// Fails if anything other than (already cleared) Kismet still references them.
        /// </summary>
        private static void Delete(ExportEntry export, ObjectDeletion deletion)
        {
            var package = export.FileRef;
            if (StaticCollectionActor.TryGetStaticCollectionActorAndIndex(export, out var collection, out var index))
            {
                var collectionExport = (ExportEntry)export.Parent;
                var properties = collectionExport.GetProperties();
                properties.GetProp<ArrayProperty<ObjectProperty>>(collection.ComponentPropName).RemoveAt(index);
                collection.LocalToWorldTransforms.RemoveAt(index);
                collectionExport.WriteProperties(properties);
                collectionExport.WriteBinary(collection);
            }
            else if (!export.IsA("Actor") || !package.RemoveFromLevelActors(export))
            {
                throw new InvalidDataException($"Deletion {deletion.Export}: {export.ClassName} isn't a level actor or a collection component");
            }

            var trash = new HashSet<IEntry>(export.GetAllDescendants()) { export };
            var referencers = trash
                .SelectMany(x => x.GetEntriesThatReferenceThisOne().Select(r => (Target: x, Referencer: r.Key, Reasons: r.Value)))
                .Where(x => !trash.Contains(x.Referencer))
                .Where(x => !(x.Referencer is ExportEntry e && e.IsA("SequenceObject"))) // Kismet is cleared before edits run
                .Where(x => !x.Reasons.All(r => r.Contains("ClientDestroyedActorContent"))) // TrashEntries cleans these
                .Select(x => $"{x.Referencer.InstancedFullPath} -> {x.Target.InstancedFullPath} ({string.Join(", ", x.Reasons)})")
                .ToList();
            if (referencers.Count > 0)
            {
                throw new InvalidDataException($"Deletion {deletion.Export}: still referenced by\n  {string.Join("\n  ", referencers)}");
            }

            EntryPruner.TrashEntryAndDescendants(export);
        }

        #endregion
    }
}
