using ProjectMilan.Pipelines.Store;
using ProjectMilanCore.Config;
using ProjectMilanCore.Config.Store;

namespace ProjectMilanCore.Tests;

[TestClass]
public class StorePromotionPackTests
{
    [TestInitialize]
    public void Initialize()
    {
        MilanPipelinesShared.InitializeTLKSet();
        MilanPipelinesShared.TLKStartIndex = 900000000;
    }

    [TestCleanup]
    public void Cleanup() => MilanPipelinesShared.Reset();

    private static StoreCatalog Catalog()
    {
        var catalog = new StoreCatalog();
        catalog.Cards.AddRange(StoreCards.All);
        catalog.Packs.AddRange(StorePacks.GetAll());
        return catalog;
    }

    private static StorePackEntry PromotionPack(StoreCatalog catalog) => catalog.Packs.Single(p => p.PackName == StorePacks.ClassPromotionPack);

    [TestMethod]
    public void PromotionPackIsUnlistedAndUnlimited()
    {
        var pack = PromotionPack(Catalog());
        Assert.AreEqual(715, pack.ID);
        Assert.IsTrue(pack.Unlisted);
        Assert.IsNull(pack.PerPlayerMax);
        Assert.IsNull(pack.OfferId);
        StringAssert.Contains(StoreCatalog.SerializeStoreInfo(pack), "CreditCost=-1");
    }

    [TestMethod]
    public void PromotionPackAwardsFiveCards()
    {
        var pack = PromotionPack(Catalog());
        Assert.AreEqual(5, pack.Contents.Sum(s => s.Quantity));
        Assert.AreEqual(4, pack.Contents.Count);
        var guaranteed = pack.Contents[0];
        Assert.AreEqual(StorePools.GoldBackup, guaranteed.BackupPool);
        Assert.IsFalse(guaranteed.Pools.Any(p => p.Pool.Name.StartsWith("banner_")), "No banners in the guaranteed slot");
        Assert.AreEqual(StorePools.PromotionCredits, pack.Contents[1].Pools.Single().Pool);
        Assert.AreEqual(StorePools.PromotionPoint, pack.Contents[2].Pools.Single().Pool);
        Assert.AreEqual(1f, pack.Contents[3].Pools.Sum(p => p.Weight), 0.0001f);
    }

    [TestMethod]
    public void PromotionCreditsPay250000()
    {
        var credits = Catalog().Cards.Single(c => c.UniqueName == "MPCredits");
        var entry = credits.Pools.Single(p => p.Pool == StorePools.PromotionCredits);
        Assert.AreEqual(250_000, entry.PVIncrementBonus);
    }

    [TestMethod]
    public void UnlistedPacksCantBeSoldOrLimited()
    {
        var catalog = Catalog();
        Assert.AreEqual(0, catalog.Validate([]).Errors.Count(e => e.Contains("unlisted")));
        PromotionPack(catalog).PerPlayerMax = 1;
        PromotionPack(catalog).PlayerVariableId = 999;
        Assert.AreEqual(1, catalog.Validate([]).Errors.Count(e => e.Contains("unlisted")));

        catalog = Catalog();
        PromotionPack(catalog).CreditCost = 5000;
        Assert.AreEqual(1, catalog.Validate([]).Errors.Count(e => e.Contains("unlisted")));

        catalog = Catalog();
        PromotionPack(catalog).OfferId = 123;
        Assert.AreEqual(1, catalog.Validate([]).Errors.Count(e => e.Contains("unlisted")));
    }
}
