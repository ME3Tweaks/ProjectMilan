properties
{
    // MILAN CHANGE
    // 2026/12/09 - Stumpy - Add Emissive to Cain (and make it slightly orange)
    VectorParameterValues = ({
                              ParameterValue = {R = 0.373614997, G = 0.00775100011, B = 0.0000570000011, A = 1.0},
                              ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                              ParameterName = 'WPN_MASTER_Emis_ColourTint'
                             }
                            )
    ScalarParameterValues = ({
                              ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                              ParameterName = 'Emissive_Blowout',
                              ParameterValue = 2.0
                             },
    // MILAN END
                             {
                              ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                              ParameterName = 'CubeMap_Intensity',
                              ParameterValue = 0.0900000036
                             }
                            )
    TextureParameterValues = ({
                               ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                               ParameterName = 'WPN_ALL_Norm_Stack',
                               ParameterValue = Texture2D'BIOG_WPN_HVY_R.HVYb.Base.WPN_HVYb_Norm'
                              },
                              {
                               ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                               ParameterName = 'WPN_ALL_Spec_Stack',
                               ParameterValue = Texture2D'BIOG_WPN_HVY_R.HVYb.Base.WPN_HVYb_Spec'
                              },
                              {
                               ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                               ParameterName = 'WPN_ALL_Diff_Stack',
                               ParameterValue = Texture2D'BIOG_WPN_HVY_R.HVYb.Base.WPN_HVYb_Diff'
                              },
                              {
                               ExpressionGUID = {A = 0, B = 0, C = 0, D = 0},
                               ParameterName = 'CubeMap',
                               ParameterValue = TextureCube'BIOG_WPN_ALL_MASTER_L.CM_Chrome'
                              }
                             )
    ParentLightingGuid = {A = -2023282611, B = 1220874167, C = 1502375589, D = -2122780116}
    Parent = RvrEffectsMaterialUser'EffectsMaterials.Users.WPN_ALL_MASTER_MAT_1a_USER'
    m_Guid = {A = -745503429, B = 1337829318, C = -660391267, D = 2034822902}
    LightingGuid = {A = -520709117, B = 1236799114, C = -1107539060, D = -994916359}
}
