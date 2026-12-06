namespace ERNPCedits;

/// <summary>One byte of a FaceParam row. Name = the game's own field name (offsets come from the Hexinton table's FaceParam record); it is the
/// internal key and only shows up in tooltips. Label = the straightforward name the builder shows and custom_npc.json uses.</summary>
internal sealed class FaceField
{
    public readonly string Name;       // the game's field name, e.g. faceGeoData00, hair_partsId (internal key)
    public readonly int Off;
    public readonly string Tab;        // face | hair | shape | body
    public readonly string Section;
    public readonly string Label;      // e.g. "Brow Ridge Height", "Hair Style", "Skin Color Red"
    public FaceField(string name, int off, string tab, string section, string label) { Name = name; Off = off; Tab = tab; Section = section; Label = label; }
    public bool IsR { get { return Name.EndsWith("_R"); } }
    public string ColorPrefix { get { return Name.Substring(0, Name.Length - 2); } }
    /// <summary>"Hair Color Red" -> "Hair Color" (only meaningful for the _R / _G / _B bytes of a colour).</summary>
    public string ColorLabel
    {
        get
        {
            foreach (string s in new string[] { " Red", " Green", " Blue" }) if (Label.EndsWith(s)) return Label.Substring(0, Label.Length - s.Length);
            return Label;
        }
    }
}

/// <summary>FaceParam (param table 25) layout, generated from the cheat table. 240 (0xF0) bytes per row.</summary>
internal static class LookDefs
{
    public const int TABLE_INDEX = 25;          // FaceParam
    public const int ROW_SIZE = 0xF0;           // last field is at +0xEF
    public const int CHARAINIT_FACE_OFF = 0xA4; // CharaInitParam.npcPlayerFaceGenId

    public static readonly FaceField[] All = new FaceField[]
    {
        new FaceField("face_partsId", 0x00, "face", "Head", "Face Type"),
        new FaceField("skin_color_R", 0x01, "face", "Skin", "Skin Color Red"),
        new FaceField("skin_color_G", 0x02, "face", "Skin", "Skin Color Green"),
        new FaceField("skin_color_B", 0x03, "face", "Skin", "Skin Color Blue"),
        new FaceField("skin_gloss", 0x04, "face", "Skin", "Skin Gloss"),
        new FaceField("skin_pores", 0x05, "face", "Skin", "Skin Pores"),
        new FaceField("face_beard", 0x06, "hair", "Beard", "Beard Stubble"),
        new FaceField("face_aroundEye", 0x07, "face", "Makeup: around the eyes", "Around Eye Makeup"),
        new FaceField("face_aroundEyeColor_R", 0x08, "face", "Makeup: around the eyes", "Around Eye Makeup Color Red"),
        new FaceField("face_aroundEyeColor_G", 0x09, "face", "Makeup: around the eyes", "Around Eye Makeup Color Green"),
        new FaceField("face_aroundEyeColor_B", 0x0A, "face", "Makeup: around the eyes", "Around Eye Makeup Color Blue"),
        new FaceField("face_cheek", 0x0B, "face", "Makeup: cheeks", "Cheek Makeup"),
        new FaceField("face_cheekColor_R", 0x0C, "face", "Makeup: cheeks", "Cheek Makeup Color Red"),
        new FaceField("face_cheekColor_G", 0x0D, "face", "Makeup: cheeks", "Cheek Makeup Color Green"),
        new FaceField("face_cheekColor_B", 0x0E, "face", "Makeup: cheeks", "Cheek Makeup Color Blue"),
        new FaceField("face_eyeLine", 0x0F, "face", "Makeup: eye line", "Eyeliner"),
        new FaceField("face_eyeLineColor_R", 0x10, "face", "Makeup: eye line", "Eyeliner Color Red"),
        new FaceField("face_eyeLineColor_G", 0x11, "face", "Makeup: eye line", "Eyeliner Color Green"),
        new FaceField("face_eyeLineColor_B", 0x12, "face", "Makeup: eye line", "Eyeliner Color Blue"),
        new FaceField("face_eyeShadowDown", 0x13, "face", "Makeup: lower eye shadow", "Lower Eyeshadow"),
        new FaceField("face_eyeShadowDownColor_R", 0x14, "face", "Makeup: lower eye shadow", "Lower Eyeshadow Color Red"),
        new FaceField("face_eyeShadowDownColor_G", 0x15, "face", "Makeup: lower eye shadow", "Lower Eyeshadow Color Green"),
        new FaceField("face_eyeShadowDownColor_B", 0x16, "face", "Makeup: lower eye shadow", "Lower Eyeshadow Color Blue"),
        new FaceField("face_eyeShadowUp", 0x17, "face", "Makeup: upper eye shadow", "Upper Eyeshadow"),
        new FaceField("face_eyeShadowUpColor_R", 0x18, "face", "Makeup: upper eye shadow", "Upper Eyeshadow Color Red"),
        new FaceField("face_eyeShadowUpColor_G", 0x19, "face", "Makeup: upper eye shadow", "Upper Eyeshadow Color Green"),
        new FaceField("face_eyeShadowUpColor_B", 0x1A, "face", "Makeup: upper eye shadow", "Upper Eyeshadow Color Blue"),
        new FaceField("face_lip", 0x1B, "face", "Makeup: lips", "Lipstick"),
        new FaceField("face_lipColor_R", 0x1C, "face", "Makeup: lips", "Lipstick Color Red"),
        new FaceField("face_lipColor_G", 0x1D, "face", "Makeup: lips", "Lipstick Color Green"),
        new FaceField("face_lipColor_B", 0x1E, "face", "Makeup: lips", "Lipstick Color Blue"),
        new FaceField("body_hair", 0x1F, "body", "Body hair", "Body Hair"),
        new FaceField("body_hairColor_R", 0x20, "body", "Body hair", "Body Hair Color Red"),
        new FaceField("body_hairColor_G", 0x21, "body", "Body hair", "Body Hair Color Green"),
        new FaceField("body_hairColor_B", 0x22, "body", "Body hair", "Body Hair Color Blue"),
        new FaceField("eye_partsId", 0x23, "hair", "Eyes (both)", "Eye Style"),
        new FaceField("eyeR_irisColor_R", 0x24, "hair", "Right eye", "Right Iris Color Red"),
        new FaceField("eyeR_irisColor_G", 0x25, "hair", "Right eye", "Right Iris Color Green"),
        new FaceField("eyeR_irisColor_B", 0x26, "hair", "Right eye", "Right Iris Color Blue"),
        new FaceField("eyeR_irisScale", 0x27, "hair", "Right eye", "Right Iris Size"),
        new FaceField("eyeR_cataract", 0x28, "hair", "Right eye", "Right Cataract"),
        new FaceField("eyeR_cataractColor_R", 0x29, "hair", "Right eye", "Right Cataract Color Red"),
        new FaceField("eyeR_cataractColor_G", 0x2A, "hair", "Right eye", "Right Cataract Color Green"),
        new FaceField("eyeR_cataractColor_B", 0x2B, "hair", "Right eye", "Right Cataract Color Blue"),
        new FaceField("eyeR_scleraColor_R", 0x2C, "hair", "Right eye", "Right Eye White Color Red"),
        new FaceField("eyeR_scleraColor_G", 0x2D, "hair", "Right eye", "Right Eye White Color Green"),
        new FaceField("eyeR_scleraColor_B", 0x2E, "hair", "Right eye", "Right Eye White Color Blue"),
        new FaceField("eyeR_irisDistance", 0x2F, "hair", "Right eye", "Right Iris Distance"),
        new FaceField("eyeL_irisColor_R", 0x30, "hair", "Left eye", "Left Iris Color Red"),
        new FaceField("eyeL_irisColor_G", 0x31, "hair", "Left eye", "Left Iris Color Green"),
        new FaceField("eyeL_irisColor_B", 0x32, "hair", "Left eye", "Left Iris Color Blue"),
        new FaceField("eyeL_irisScale", 0x33, "hair", "Left eye", "Left Iris Size"),
        new FaceField("eyeL_cataract", 0x34, "hair", "Left eye", "Left Cataract"),
        new FaceField("eyeL_cataractColor_R", 0x35, "hair", "Left eye", "Left Cataract Color Red"),
        new FaceField("eyeL_cataractColor_G", 0x36, "hair", "Left eye", "Left Cataract Color Green"),
        new FaceField("eyeL_cataractColor_B", 0x37, "hair", "Left eye", "Left Cataract Color Blue"),
        new FaceField("eyeL_scleraColor_R", 0x38, "hair", "Left eye", "Left Eye White Color Red"),
        new FaceField("eyeL_scleraColor_G", 0x39, "hair", "Left eye", "Left Eye White Color Green"),
        new FaceField("eyeL_scleraColor_B", 0x3A, "hair", "Left eye", "Left Eye White Color Blue"),
        new FaceField("eyeL_irisDistance", 0x3B, "hair", "Left eye", "Left Iris Distance"),
        new FaceField("hair_partsId", 0x3C, "hair", "Hair", "Hair Style"),
        new FaceField("hair_color_R", 0x3D, "hair", "Hair", "Hair Color Red"),
        new FaceField("hair_color_G", 0x3E, "hair", "Hair", "Hair Color Green"),
        new FaceField("hair_color_B", 0x3F, "hair", "Hair", "Hair Color Blue"),
        new FaceField("hair_shininess", 0x40, "hair", "Hair", "Hair Shininess"),
        new FaceField("hair_rootBlack", 0x41, "hair", "Hair", "Hair Dark Roots"),
        new FaceField("hair_whiteDensity", 0x42, "hair", "Hair", "Hair Gray Density"),
        new FaceField("beard_partsId", 0x43, "hair", "Beard", "Beard Style"),
        new FaceField("beard_color_R", 0x44, "hair", "Beard", "Beard Color Red"),
        new FaceField("beard_color_G", 0x45, "hair", "Beard", "Beard Color Green"),
        new FaceField("beard_color_B", 0x46, "hair", "Beard", "Beard Color Blue"),
        new FaceField("beard_shininess", 0x47, "hair", "Beard", "Beard Shininess"),
        new FaceField("beard_rootBlack", 0x48, "hair", "Beard", "Beard Dark Roots"),
        new FaceField("beard_whiteDensity", 0x49, "hair", "Beard", "Beard Gray Density"),
        new FaceField("eyebrow_partsId", 0x4A, "hair", "Eyebrows", "Eyebrow Style"),
        new FaceField("eyebrow_color_R", 0x4B, "hair", "Eyebrows", "Eyebrow Color Red"),
        new FaceField("eyebrow_color_G", 0x4C, "hair", "Eyebrows", "Eyebrow Color Green"),
        new FaceField("eyebrow_color_B", 0x4D, "hair", "Eyebrows", "Eyebrow Color Blue"),
        new FaceField("eyebrow_shininess", 0x4E, "hair", "Eyebrows", "Eyebrow Shininess"),
        new FaceField("eyebrow_rootBlack", 0x4F, "hair", "Eyebrows", "Eyebrow Dark Roots"),
        new FaceField("eyebrow_whiteDensity", 0x50, "hair", "Eyebrows", "Eyebrow Gray Density"),
        new FaceField("eyelash_partsId", 0x51, "hair", "Eyelashes", "Eyelash Style"),
        new FaceField("eyelash_color_R", 0x52, "hair", "Eyelashes", "Eyelash Color Red"),
        new FaceField("eyelash_color_G", 0x53, "hair", "Eyelashes", "Eyelash Color Green"),
        new FaceField("eyelash_color_B", 0x54, "hair", "Eyelashes", "Eyelash Color Blue"),
        new FaceField("accessories_partsId", 0x55, "face", "Accessories", "Accessory Style"),
        new FaceField("accessories_color_R", 0x56, "face", "Accessories", "Accessory Color Red"),
        new FaceField("accessories_color_G", 0x57, "face", "Accessories", "Accessory Color Green"),
        new FaceField("accessories_color_B", 0x58, "face", "Accessories", "Accessory Color Blue"),
        new FaceField("decal_partsId", 0x59, "face", "Tattoo (face paint)", "Tattoo Style"),
        new FaceField("decal_posX", 0x5A, "face", "Tattoo (face paint)", "Tattoo Horizontal Position"),
        new FaceField("decal_posY", 0x5B, "face", "Tattoo (face paint)", "Tattoo Vertical Position"),
        new FaceField("decal_angle", 0x5C, "face", "Tattoo (face paint)", "Tattoo Angle"),
        new FaceField("decal_scale", 0x5D, "face", "Tattoo (face paint)", "Tattoo Size"),
        new FaceField("decal_color_R", 0x5E, "face", "Tattoo (face paint)", "Tattoo Color Red"),
        new FaceField("decal_color_G", 0x5F, "face", "Tattoo (face paint)", "Tattoo Color Green"),
        new FaceField("decal_color_B", 0x60, "face", "Tattoo (face paint)", "Tattoo Color Blue"),
        new FaceField("decal_gloss", 0x61, "face", "Tattoo (face paint)", "Tattoo Gloss"),
        new FaceField("decal_mirror", 0x62, "face", "Tattoo (face paint)", "Tattoo Mirror"),
        new FaceField("chrBodyScaleHead", 0x63, "body", "Body Size", "Head Size"),
        new FaceField("chrBodyScaleBreast", 0x64, "body", "Body Size", "Chest Size"),
        new FaceField("chrBodyScaleAbdomen", 0x65, "body", "Body Size", "Abdomen Size"),
        new FaceField("chrBodyScaleRArm", 0x66, "body", "Body Size", "Right Arm Size"),
        new FaceField("chrBodyScaleRLeg", 0x67, "body", "Body Size", "Right Leg Size"),
        new FaceField("chrBodyScaleLArm", 0x68, "body", "Body Size", "Left Arm Size"),
        new FaceField("chrBodyScaleLLeg", 0x69, "body", "Body Size", "Left Leg Size"),
        new FaceField("burn_scar", 0x6A, "face", "Scar", "Burn Scar"),
        new FaceField("age", 0x71, "face", "Age, gender and caricature", "Age"),
        new FaceField("gender", 0x72, "face", "Age, gender and caricature", "Gender"),
        new FaceField("caricatureGeometry", 0x73, "face", "Age, gender and caricature", "Caricature Shape"),
        new FaceField("caricatureTexture", 0x74, "face", "Age, gender and caricature", "Caricature Texture"),
        new FaceField("faceGeoData00", 0x75, "shape", "Brow Ridge", "Brow Ridge Height"),
        new FaceField("faceGeoData01", 0x76, "shape", "Brow Ridge", "Inner Brow Ridge"),
        new FaceField("faceGeoData02", 0x77, "shape", "Brow Ridge", "Outer Brow Ridge"),
        new FaceField("faceGeoData03", 0x78, "shape", "Cheeks", "Cheekbone Height"),
        new FaceField("faceGeoData04", 0x79, "shape", "Cheeks", "Cheekbone Depth"),
        new FaceField("faceGeoData05", 0x7A, "shape", "Cheeks", "Cheekbone Width"),
        new FaceField("faceGeoData06", 0x7B, "shape", "Cheeks", "Cheekbone Protrusion"),
        new FaceField("faceGeoData07", 0x7C, "shape", "Cheeks", "Cheeks"),
        new FaceField("faceGeoData08", 0x7D, "shape", "Chin", "Chin Tip Position"),
        new FaceField("faceGeoData09", 0x7E, "shape", "Chin", "Chin Length"),
        new FaceField("faceGeoData10", 0x7F, "shape", "Chin", "Chin Protrusion"),
        new FaceField("faceGeoData11", 0x80, "shape", "Chin", "Chin Depth"),
        new FaceField("faceGeoData12", 0x81, "shape", "Chin", "Chin Size"),
        new FaceField("faceGeoData13", 0x82, "shape", "Chin", "Chin Height"),
        new FaceField("faceGeoData14", 0x83, "shape", "Chin", "Chin Width"),
        new FaceField("faceGeoData15", 0x84, "shape", "Eyes", "Eye Position"),
        new FaceField("faceGeoData16", 0x85, "shape", "Eyes", "Eye Size"),
        new FaceField("faceGeoData17", 0x86, "shape", "Eyes", "Eye Slant"),
        new FaceField("faceGeoData18", 0x87, "shape", "Eyes", "Eye Spacing"),
        new FaceField("faceGeoData19", 0x88, "shape", "Nose", "Nose Size"),
        new FaceField("faceGeoData20", 0x89, "shape", "Facial Balance", "Nose/Forehead Ratio"),
        new FaceField("faceGeoData21", 0x8A, "shape", "Unnamed Face Shape Sliders", "Unnamed Face Shape 21"),
        new FaceField("faceGeoData22", 0x8B, "shape", "Facial Balance", "Face Protrusion"),
        new FaceField("faceGeoData23", 0x8C, "shape", "Facial Balance", "Vertical Face Ratio"),
        new FaceField("faceGeoData24", 0x8D, "shape", "Facial Balance", "Facial Feature Slant"),
        new FaceField("faceGeoData25", 0x8E, "shape", "Facial Balance", "Horizontal Face Ratio"),
        new FaceField("faceGeoData26", 0x8F, "shape", "Unnamed Face Shape Sliders", "Unnamed Face Shape 26"),
        new FaceField("faceGeoData27", 0x90, "shape", "Forehead", "Forehead Depth"),
        new FaceField("faceGeoData28", 0x91, "shape", "Forehead", "Forehead Protrusion"),
        new FaceField("faceGeoData29", 0x92, "shape", "Unnamed Face Shape Sliders", "Unnamed Face Shape 29"),
        new FaceField("faceGeoData30", 0x93, "shape", "Jaw", "Jaw Protrusion"),
        new FaceField("faceGeoData31", 0x94, "shape", "Jaw", "Jaw Width"),
        new FaceField("faceGeoData32", 0x95, "shape", "Jaw", "Lower Jaw"),
        new FaceField("faceGeoData33", 0x96, "shape", "Jaw", "Jaw Contour"),
        new FaceField("faceGeoData34", 0x97, "shape", "Lips", "Lip Shape"),
        new FaceField("faceGeoData35", 0x98, "shape", "Lips", "Lip Size"),
        new FaceField("faceGeoData36", 0x99, "shape", "Lips", "Lip Fullness"),
        new FaceField("faceGeoData37", 0x9A, "shape", "Lips", "Mouth Expression"),
        new FaceField("faceGeoData38", 0x9B, "shape", "Lips", "Lip Protrusion"),
        new FaceField("faceGeoData39", 0x9C, "shape", "Lips", "Lip Thickness"),
        new FaceField("faceGeoData40", 0x9D, "shape", "Mouth", "Mouth Protrusion"),
        new FaceField("faceGeoData41", 0x9E, "shape", "Mouth", "Mouth Slant"),
        new FaceField("faceGeoData42", 0x9F, "shape", "Mouth", "Mouth Occlusion"),
        new FaceField("faceGeoData43", 0xA0, "shape", "Mouth", "Mouth Position"),
        new FaceField("faceGeoData44", 0xA1, "shape", "Mouth", "Mouth Width"),
        new FaceField("faceGeoData45", 0xA2, "shape", "Mouth", "Mouth-Chin Distance"),
        new FaceField("faceGeoData46", 0xA3, "shape", "Nose Ridge", "Nose Ridge Depth"),
        new FaceField("faceGeoData47", 0xA4, "shape", "Nose Ridge", "Nose Ridge Length"),
        new FaceField("faceGeoData48", 0xA5, "shape", "Nose", "Nose Position"),
        new FaceField("faceGeoData49", 0xA6, "shape", "Nose", "Nose Tip Height"),
        new FaceField("faceGeoData50", 0xA7, "shape", "Nostrils", "Nostril Slant"),
        new FaceField("faceGeoData51", 0xA8, "shape", "Nostrils", "Nostril Size"),
        new FaceField("faceGeoData52", 0xA9, "shape", "Nostrils", "Nostril Width"),
        new FaceField("faceGeoData53", 0xAA, "shape", "Nose", "Nose Protrusion"),
        new FaceField("faceGeoData54", 0xAB, "shape", "Nose Bridge", "Nose Bridge Height"),
        new FaceField("faceGeoData55", 0xAC, "shape", "Nose Bridge", "Nose Bridge Protrusion 1"),
        new FaceField("faceGeoData56", 0xAD, "shape", "Nose Bridge", "Nose Bridge Protrusion 2"),
        new FaceField("faceGeoData57", 0xAE, "shape", "Nose Bridge", "Nose Bridge Width"),
        new FaceField("faceGeoData58", 0xAF, "shape", "Nose", "Nose Height"),
        new FaceField("faceGeoData59", 0xB0, "shape", "Nose", "Nose Slant"),
        new FaceField("faceGeoData60", 0xB1, "shape", "Unnamed Face Shape Sliders", "Unnamed Face Shape 60"),
        new FaceField("faceTexData00", 0xB2, "shape", "Face Texture", "Face Texture 00"),
        new FaceField("faceTexData01", 0xB3, "shape", "Face Texture", "Face Texture 01"),
        new FaceField("faceTexData02", 0xB4, "shape", "Face Texture", "Face Texture 02"),
        new FaceField("faceTexData03", 0xB5, "shape", "Face Texture", "Face Texture 03"),
        new FaceField("faceTexData04", 0xB6, "shape", "Face Texture", "Face Texture 04"),
        new FaceField("faceTexData05", 0xB7, "shape", "Face Texture", "Face Texture 05"),
        new FaceField("faceTexData06", 0xB8, "shape", "Face Texture", "Face Texture 06"),
        new FaceField("faceTexData07", 0xB9, "shape", "Face Texture", "Face Texture 07"),
        new FaceField("faceTexData08", 0xBA, "shape", "Face Texture", "Face Texture 08"),
        new FaceField("faceTexData09", 0xBB, "shape", "Face Texture", "Face Texture 09"),
        new FaceField("faceTexData10", 0xBC, "shape", "Face Texture", "Face Texture 10"),
        new FaceField("faceTexData11", 0xBD, "shape", "Face Texture", "Face Texture 11"),
        new FaceField("faceTexData12", 0xBE, "shape", "Face Texture", "Face Texture 12"),
        new FaceField("faceTexData13", 0xBF, "shape", "Face Texture", "Face Texture 13"),
        new FaceField("faceTexData14", 0xC0, "shape", "Face Texture", "Face Texture 14"),
        new FaceField("faceTexData15", 0xC1, "shape", "Face Texture", "Face Texture 15"),
        new FaceField("faceTexData16", 0xC2, "shape", "Face Texture", "Face Texture 16"),
        new FaceField("faceTexData17", 0xC3, "shape", "Face Texture", "Face Texture 17"),
        new FaceField("faceTexData18", 0xC4, "shape", "Face Texture", "Face Texture 18"),
        new FaceField("faceTexData19", 0xC5, "shape", "Face Texture", "Face Texture 19"),
        new FaceField("faceTexData20", 0xC6, "shape", "Face Texture", "Face Texture 20"),
        new FaceField("faceTexData21", 0xC7, "shape", "Face Texture", "Face Texture 21"),
        new FaceField("faceTexData22", 0xC8, "shape", "Face Texture", "Face Texture 22"),
        new FaceField("faceTexData23", 0xC9, "shape", "Face Texture", "Face Texture 23"),
        new FaceField("faceTexData24", 0xCA, "shape", "Face Texture", "Face Texture 24"),
        new FaceField("faceTexData25", 0xCB, "shape", "Face Texture", "Face Texture 25"),
        new FaceField("faceTexData26", 0xCC, "shape", "Face Texture", "Face Texture 26"),
        new FaceField("faceTexData27", 0xCD, "shape", "Face Texture", "Face Texture 27"),
        new FaceField("faceTexData28", 0xCE, "shape", "Face Texture", "Face Texture 28"),
        new FaceField("faceTexData29", 0xCF, "shape", "Face Texture", "Face Texture 29"),
        new FaceField("faceTexData30", 0xD0, "shape", "Face Texture", "Face Texture 30"),
        new FaceField("faceTexData31", 0xD1, "shape", "Face Texture", "Face Texture 31"),
        new FaceField("faceTexData32", 0xD2, "shape", "Face Texture", "Face Texture 32"),
        new FaceField("faceTexData33", 0xD3, "shape", "Face Texture", "Face Texture 33"),
        new FaceField("faceTexData34", 0xD4, "shape", "Face Texture", "Face Texture 34"),
        new FaceField("faceTexData35", 0xD5, "shape", "Face Texture", "Face Texture 35"),
        new FaceField("faceGeoAsymData00", 0xD6, "shape", "Left/Right Asymmetry", "Face Asymmetry 00"),
        new FaceField("faceGeoAsymData01", 0xD7, "shape", "Left/Right Asymmetry", "Face Asymmetry 01"),
        new FaceField("faceGeoAsymData02", 0xD8, "shape", "Left/Right Asymmetry", "Face Asymmetry 02"),
        new FaceField("faceGeoAsymData03", 0xD9, "shape", "Left/Right Asymmetry", "Face Asymmetry 03"),
        new FaceField("faceGeoAsymData04", 0xDA, "shape", "Left/Right Asymmetry", "Face Asymmetry 04"),
        new FaceField("faceGeoAsymData05", 0xDB, "shape", "Left/Right Asymmetry", "Face Asymmetry 05"),
        new FaceField("faceGeoAsymData06", 0xDC, "shape", "Left/Right Asymmetry", "Face Asymmetry 06"),
        new FaceField("faceGeoAsymData07", 0xDD, "shape", "Left/Right Asymmetry", "Face Asymmetry 07"),
        new FaceField("faceGeoAsymData08", 0xDE, "shape", "Left/Right Asymmetry", "Face Asymmetry 08"),
        new FaceField("faceGeoAsymData09", 0xDF, "shape", "Left/Right Asymmetry", "Face Asymmetry 09"),
        new FaceField("faceGeoAsymData10", 0xE0, "shape", "Left/Right Asymmetry", "Face Asymmetry 10"),
        new FaceField("faceGeoAsymData11", 0xE1, "shape", "Left/Right Asymmetry", "Face Asymmetry 11"),
        new FaceField("faceGeoAsymData12", 0xE2, "shape", "Left/Right Asymmetry", "Face Asymmetry 12"),
        new FaceField("faceGeoAsymData13", 0xE3, "shape", "Left/Right Asymmetry", "Face Asymmetry 13"),
        new FaceField("faceGeoAsymData14", 0xE4, "shape", "Left/Right Asymmetry", "Face Asymmetry 14"),
        new FaceField("faceGeoAsymData15", 0xE5, "shape", "Left/Right Asymmetry", "Face Asymmetry 15"),
        new FaceField("faceGeoAsymData16", 0xE6, "shape", "Left/Right Asymmetry", "Face Asymmetry 16"),
        new FaceField("faceGeoAsymData17", 0xE7, "shape", "Left/Right Asymmetry", "Face Asymmetry 17"),
        new FaceField("faceGeoAsymData18", 0xE8, "shape", "Left/Right Asymmetry", "Face Asymmetry 18"),
        new FaceField("faceGeoAsymData19", 0xE9, "shape", "Left/Right Asymmetry", "Face Asymmetry 19"),
        new FaceField("faceGeoAsymData20", 0xEA, "shape", "Left/Right Asymmetry", "Face Asymmetry 20"),
        new FaceField("faceGeoAsymData21", 0xEB, "shape", "Left/Right Asymmetry", "Face Asymmetry 21"),
        new FaceField("faceGeoAsymData22", 0xEC, "shape", "Left/Right Asymmetry", "Face Asymmetry 22"),
        new FaceField("faceGeoAsymData23", 0xED, "shape", "Left/Right Asymmetry", "Face Asymmetry 23"),
        new FaceField("faceGeoAsymData24", 0xEE, "shape", "Left/Right Asymmetry", "Face Asymmetry 24"),
        new FaceField("faceGeoAsymData25", 0xEF, "shape", "Left/Right Asymmetry", "Face Asymmetry 25"),
    };

    public static readonly string[] FaceSections = new string[] { "Head", "Skin", "Age, gender and caricature", "Makeup: around the eyes", "Makeup: cheeks", "Makeup: eye line", "Makeup: lower eye shadow", "Makeup: upper eye shadow", "Makeup: lips", "Tattoo (face paint)", "Scar", "Accessories" };
    public static readonly string[] HairSections = new string[] { "Hair", "Beard", "Eyebrows", "Eyelashes", "Eyes (both)", "Right eye", "Left eye" };
    public static readonly string[] BodySections = new string[] { "Body Size", "Body hair" };
    public static readonly string[] ShapeSections = new string[] { "Facial Balance", "Forehead", "Brow Ridge", "Eyes", "Nose", "Nose Ridge", "Nose Bridge", "Nostrils", "Cheeks", "Lips", "Mouth", "Chin", "Jaw", "Unnamed Face Shape Sliders", "Left/Right Asymmetry", "Face Texture" };

    /// <summary>Tab ids in the order the builder (and custom_npc.json) lists them.</summary>
    public static readonly string[] TabIds = new string[] { "face", "hair", "shape", "body" };

    public static string TabTitle(string tab)
    {
        if (tab == "face") return "Face";
        if (tab == "hair") return "Hair and Eyes";
        if (tab == "shape") return "Face Shape";
        return "Body";
    }

    /// <summary>By the game's own field name (the key used inside a Build's Face dictionary).</summary>
    public static readonly Dictionary<string, FaceField> ByName = BuildIndex();

    static readonly Dictionary<string, FaceField> byKey = BuildKeyIndex();

    static Dictionary<string, FaceField> BuildIndex()
    {
        Dictionary<string, FaceField> d = new Dictionary<string, FaceField>();
        foreach (FaceField f in All) d[f.Name] = f;
        return d;
    }

    /// <summary>Lower-case letters and digits only, so "Brow Ridge Height", "brow ridge height" and "browridgeheight" are the same key.</summary>
    static string Norm(string s)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (char c in s) if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
        return sb.ToString();
    }

    static Dictionary<string, FaceField> BuildKeyIndex()
    {
        Dictionary<string, FaceField> d = new Dictionary<string, FaceField>();
        foreach (FaceField f in All) { d[Norm(f.Label)] = f; d[Norm(f.Name)] = f; }     // new names and the old game names both load
        return d;
    }

    /// <summary>Finds a field by its straightforward name or by the game's own name (any case, spaces / underscores ignored).</summary>
    public static FaceField Find(string key)
    {
        FaceField f;
        return key != null && byKey.TryGetValue(Norm(key), out f) ? f : null;
    }

    public static string[] SectionsOf(string tab)
    {
        if (tab == "face") return FaceSections;
        if (tab == "hair") return HairSections;
        if (tab == "body") return BodySections;
        return ShapeSections;
    }

    public static List<FaceField> InSection(string tab, string section)
    {
        List<FaceField> l = new List<FaceField>();
        foreach (FaceField f in All) if (f.Tab == tab && f.Section == section) l.Add(f);
        return l;
    }

    /// <summary>How many of the known face fields a face does not hold a value for.</summary>
    public static int Missing(Dictionary<string, int> face)
    {
        int n = 0;
        foreach (FaceField f in All) if (!face.ContainsKey(f.Name)) n++;
        return n;
    }

    // ------------------------------------------------------------------ custom_npc.json  ("face")
    /// <summary>{ "Face": { "Skin": { "Skin Color Red": 158, ... }, ... }, "Hair and Eyes": { ... }, "Face Shape": { ... }, "Body": { ... } }
    /// Grouped like the builder's tabs and sections, every value under its straightforward name, written in the builder's order.</summary>
    public static Dictionary<string, object> FaceToJson(Dictionary<string, int> face)
    {
        OrderedObject root = new OrderedObject();
        foreach (string tab in TabIds)
        {
            OrderedObject tabObj = new OrderedObject();
            foreach (string sec in SectionsOf(tab))
            {
                OrderedObject secObj = new OrderedObject();
                foreach (FaceField f in InSection(tab, sec))
                {
                    int v;
                    if (face.TryGetValue(f.Name, out v)) secObj[f.Label] = Math.Max(0, Math.Min(255, v));
                }
                if (secObj.Count > 0) tabObj[sec] = secObj;
            }
            if (tabObj.Count > 0) root[TabTitle(tab)] = tabObj;
        }
        return root;
    }

    /// <summary>Reads a "face" value into a Build's Face dictionary (keys = game field names). Accepts the grouped layout above, one flat
    /// object, and the old files written with the game's own names (skin_color_R, faceGeoData00 ...). Returns how many values were read;
    /// names that match no field are added to unknown.</summary>
    public static int FaceFromJson(object v, Dictionary<string, int> into, List<string> unknown)
    {
        int n = 0;
        Walk(v, null, into, unknown, ref n);
        return n;
    }

    static void Walk(object v, string key, Dictionary<string, int> into, List<string> unknown, ref int n)
    {
        Dictionary<string, object> d = v as Dictionary<string, object>;
        if (d != null)
        {
            foreach (KeyValuePair<string, object> kv in d) Walk(kv.Value, kv.Key, into, unknown, ref n);
            return;
        }
        if (key == null) return;
        int? iv = Json.Int(v);
        if (!iv.HasValue) return;
        FaceField f = Find(key);
        if (f == null) { unknown.Add(key); return; }
        into[f.Name] = Math.Max(0, Math.Min(255, iv.Value));
        n++;
    }
}
