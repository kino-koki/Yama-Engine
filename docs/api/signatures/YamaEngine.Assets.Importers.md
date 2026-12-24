# 签名倒排索引 · `YamaEngine.Assets.Importers`

> 705 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 705 |
| 不同成员名 | 454 |
| 涉及类型 | 102 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0x46546C67` | `GlbHeader` | `uint Magic;       // 0x46546C67 = "glTF"` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 403 |
| `0x4E4F534A` | `GlbChunk` | `uint ChunkType;   // 0x4E4F534A = JSON, 0x004E4942 = BIN` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 412 |
| `2` | `GlbHeader` | `uint Version;     // 2` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 404 |
| `5120` | `GltfAccessor` | `int ComponentType;  // 5120=BYTE,5121=UBYTE,5122=SHORT,5123=USHORT,5125=UINT,5126=FLOAT` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 260 |
| `AlembicImporter` | `AlembicImporter` | `AlembicImporter(string filePath)` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 163 |
| `AlphaCutoff` | `GltfMaterial` | `float AlphaCutoff = 0.5f` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 180 |
| `AlphaHandling` | `TextureImportOptions` | `AlphaHandling AlphaHandling = AlphaHandling.Premultiplied` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 132 |
| `AlphaMode` | `GltfMaterial` | `string AlphaMode = "OPAQUE"` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 179 |
| `Ambient` | `FbxImporter` | `float[] Ambient` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 560 |
| `AnimationImporter` | `AnimationImporter` | `AnimationImporter(string filePath)` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 131 |
| `ArrayBool` | `FbxBinaryTypeCodes` | `const char ArrayBool   = 'b';  // bool[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 102 |
| `ArrayByte` | `FbxBinaryTypeCodes` | `const char ArrayByte   = 'B';  // byte[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 103 |
| `ArrayDouble` | `FbxBinaryTypeCodes` | `const char ArrayDouble = 'd';  // float64[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 101 |
| `ArrayFloat` | `FbxBinaryTypeCodes` | `const char ArrayFloat  = 'f';  // float32[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 100 |
| `ArrayInt16` | `FbxBinaryTypeCodes` | `const char ArrayInt16  = 'y';  // int16[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 104 |
| `ArrayInt32` | `FbxBinaryTypeCodes` | `const char ArrayInt32  = 'i';  // int32[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 98 |
| `ArrayInt64` | `FbxBinaryTypeCodes` | `const char ArrayInt64  = 'l';  // int64[]` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 99 |
| `ArrayValue` | `FbxBinaryProperty` | `Array? ArrayValue` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 63 |
| `AspectRatio` | `GltfCameraPerspective` | `float AspectRatio = 0f` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 313 |
| `AssetImportManager` | `AssetImportManager` | `AssetImportManager()` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 233 |
| `Attribute` | `StlTriangle` | `ushort Attribute` | `YamaEngine/Assets/Importers/STLImporter.cs` | 82 |
| `AttributeId` | `FbxImporter` | `long? AttributeId` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 578 |
| `BakeDeformAnimation` | `AbcImportOptions` | `bool BakeDeformAnimation = true` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 57 |
| `BakeFrameRate` | `AbcImportOptions` | `float BakeFrameRate = 30f` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 60 |
| `BaseColorFactor` | `GltfPbrMetallicRoughness` | `float[]? BaseColorFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 188 |
| `BaseColorTexture` | `GltfPbrMetallicRoughness` | `int? BaseColorTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 189 |
| `BindPoseLocal` | `InterchangeBone` | `Matrix4x4 BindPoseLocal = Matrix4x4.Identity` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 319 |
| `BitsPerChannel` | `ImportedTexture` | `int BitsPerChannel = 8` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 64 |
| `BitsPerSample` | `ImportedAudio` | `int BitsPerSample` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 70 |
| `BoneIndex` | `InterchangeNode` | `int BoneIndex = -1` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 129 |
| `BoneIndex3` | `InterchangeVertexWeight` | `int BoneIndex0; public int BoneIndex1; public int BoneIndex2; public int BoneIndex3` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 194 |
| `BoneName` | `InterchangeBoneTrack` | `string BoneName = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 360 |
| `Buffer` | `GltfBufferView` | `int Buffer` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 248 |
| `BufferView` | `GltfAccessor` | `int? BufferView` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 258 |
| `BufferView` | `GltfImage` | `int? BufferView` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 224 |
| `ByteLength` | `GltfBuffer` | `int ByteLength` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 241 |
| `ByteLength` | `GltfBufferView` | `int ByteLength` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 250 |
| `ByteOffset` | `GltfAccessor` | `int ByteOffset` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 259 |
| `ByteOffset` | `GltfBufferView` | `int ByteOffset` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 249 |
| `ByteStride` | `GltfBufferView` | `int? ByteStride` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 251 |
| `CachedResults` | `ImportManagerStats` | `int CachedResults` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 638 |
| `Camera` | `GltfNode` | `int? Camera` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 138 |
| `CanRead` | `XzStream` | `override bool CanRead` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 753 |
| `CanSeek` | `XzStream` | `override bool CanSeek` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 754 |
| `CanWrite` | `XzStream` | `override bool CanWrite` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 755 |
| `ChannelCount` | `BvhNode` | `int ChannelCount` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 108 |
| `ChannelOrder` | `BvhNode` | `string ChannelOrder = string.Empty; // 如 "Xposition Yposition Zposition Zrotation Xrotation Yrotation"` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 107 |
| `Channels` | `BvhNode` | `int[] Channels = new int[6]; // 通道索引（-1=无此通道）` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 106 |
| `Channels` | `ImportedAudio` | `int Channels` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 67 |
| `Channels` | `ImportedTexture` | `int Channels = 4` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 67 |
| `ChunkLength` | `GlbChunk` | `uint ChunkLength` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 411 |
| `ClearCache` | `AssetImportManager` | `void ClearCache()` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 566 |
| `Color` | `PlyVertex` | `Vector4 Color` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 107 |
| `ColorScale` | `PlyImportOptions` | `float ColorScale = 1f / 255f` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 49 |
| `ColorSpace` | `TextureImportOptions` | `TextureColorSpace ColorSpace = TextureColorSpace.sRGB` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 108 |
| `Colors` | `FbxImporter` | `float[] Colors` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 542 |
| `CompressAnimation` | `AnimationImportOptions` | `bool CompressAnimation = true` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 44 |
| `Compression` | `TextureImportOptions` | `TextureCompression Compression = TextureCompression.Auto` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 129 |
| `CompressionTolerance` | `AnimationImportOptions` | `float CompressionTolerance = 0.001f` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 47 |
| `ComputeCrc64` | `FbxBinaryParser` | `static ulong ComputeCrc64(byte[] data)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 666 |
| `ConvertBVHRotationOrder` | `AnimationImportOptions` | `bool ConvertBVHRotationOrder = true` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 68 |
| `ConvertToLeftHanded` | `AbcImportOptions` | `bool ConvertToLeftHanded = true` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 42 |
| `ConvertToLeftHanded` | `GltfImportOptions` | `bool ConvertToLeftHanded = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 43 |
| `ConvertToLeftHanded` | `UsdAdvancedImportOptions` | `bool ConvertToLeftHanded = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 253 |
| `Copyright` | `GltfAsset` | `string Copyright = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 123 |
| `Cost` | `MeshSimplifier` | `double Cost` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 131 |
| `Count` | `GltfAccessor` | `int Count` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 261 |
| `Count` | `PlyElement` | `int Count` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 97 |
| `Data` | `GlbChunk` | `byte[] Data` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 413 |
| `Data` | `UsdCrateParser` | `UsdCrateData Data` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 154 |
| `DetectFileType` | `AssetImportManager` | `string DetectFileType(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 284 |
| `DetectFormat` | `AudioImporter` | `static AudioFormat DetectFormat(string filePath)` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 253 |
| `DetectFormat` | `TextureImporter` | `static ImageFormat DetectFormat(string filePath)` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 337 |
| `DetectLoopPoints` | `AudioImportOptions` | `bool DetectLoopPoints = false` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 129 |
| `DetectLooping` | `AnimationImportOptions` | `bool DetectLooping = false` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 56 |
| `Diffuse` | `FbxImporter` | `float[] Diffuse` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 557 |
| `DiffuseColor` | `InterchangeMaterial` | `Vector3 DiffuseColor = Vector3.One` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 248 |
| `DiffuseFactor` | `GltfPbrSpecularGlossiness` | `float[]? DiffuseFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 197 |
| `DiffuseTexture` | `GltfPbrSpecularGlossiness` | `int? DiffuseTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 198 |
| `DiffuseTexturePath` | `InterchangeMaterial` | `string DiffuseTexturePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 269 |
| `Dispose` | `AssetImportManager` | `void Dispose()` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 615 |
| `Dispose` | `FbxBinaryParser` | `void Dispose()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 729 |
| `Dispose` | `UsdCrateParser` | `void Dispose()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 706 |
| `Dispose` | `XzStream` | `override void Dispose(bool disposing)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 771 |
| `Double` | `FbxBinaryTypeCodes` | `const char Double  = 'D';  // 64-bit double` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 88 |
| `DoubleSided` | `GltfMaterial` | `bool DoubleSided = false` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 181 |
| `DoubleSided` | `InterchangeMaterial` | `bool DoubleSided = false` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 266 |
| `DracoDecompressCallback` | `GltfImportOptions` | `Func<byte[], int, int, byte[]>? DracoDecompressCallback` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 76 |
| `Duration` | `ImportedAudio` | `double Duration` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 76 |
| `Duration` | `InterchangeAnimationClip` | `float Duration` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 338 |
| `ElapsedMs` | `ImportResult` | `long ElapsedMs` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 54 |
| `Emissive` | `FbxImporter` | `float[] Emissive` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 558 |
| `EmissiveColor` | `InterchangeMaterial` | `Vector3 EmissiveColor = Vector3.Zero` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 251 |
| `EmissiveFactor` | `GltfMaterial` | `float[]? EmissiveFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 175 |
| `EmissiveIntensity` | `InterchangeMaterial` | `float EmissiveIntensity = 0f` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 254 |
| `EmissiveTexture` | `GltfMaterial` | `int? EmissiveTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 178 |
| `EmissiveTexturePath` | `InterchangeMaterial` | `string EmissiveTexturePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 281 |
| `EnableCache` | `AssetImportManager` | `bool EnableCache = true` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 214 |
| `EnableMagicDetection` | `AssetImportManager` | `bool EnableMagicDetection = true` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 217 |
| `EndTime` | `AbcImportOptions` | `double? EndTime = null` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 48 |
| `EndTime` | `AnimationSplitRange` | `float EndTime` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 79 |
| `EnqueueBatch` | `AssetImportManager` | `List<ImportTask> EnqueueBatch(IEnumerable<string> filePaths)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 449 |
| `EnqueueImport` | `AssetImportManager` | `ImportTask EnqueueImport(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 429 |
| `Equals` | `Vector3EqualityComparer` | `bool Equals(Vector3 a, Vector3 b)` | `YamaEngine/Assets/Importers/STLImporter.cs` | 585 |
| `Evaluate` | `MeshSimplifier` | `double Evaluate(Vector3 v)` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 117 |
| `ExpandInstances` | `UsdAdvancedImportOptions` | `bool ExpandInstances = false` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 277 |
| `Extensions` | `GltfDocument` | `JsonElement? Extensions = null` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 115 |
| `Extensions` | `GltfMaterial` | `JsonElement? Extensions = null` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 183 |
| `Extensions` | `GltfPrimitive` | `JsonElement? Extensions = null` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 162 |
| `ExtractRootMotion` | `AnimationImportOptions` | `bool ExtractRootMotion = false` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 50 |
| `Extras` | `GltfDocument` | `JsonElement? Extras = null` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 116 |
| `FaceCounts` | `AbcMeshSample` | `int[] FaceCounts = Array.Empty<int>()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 130 |
| `FaceIndices` | `AbcMeshSample` | `int[] FaceIndices = Array.Empty<int>()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 129 |
| `FbxAsciiLexer` | `FbxImporter` | `FbxAsciiLexer(string text)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 235 |
| `FbxAsciiParser` | `FbxImporter` | `FbxAsciiParser(List<FbxToken> tokens)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 354 |
| `FbxBinaryParser` | `FbxBinaryParser` | `FbxBinaryParser(string filePath)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 137 |
| `FbxClusterData` | `FbxImporter` | `FbxClusterData()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 591 |
| `FbxImporter` | `FbxImporter` | `FbxImporter(string filePath)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 37 |
| `FbxPoseData` | `FbxImporter` | `FbxPoseData()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 609 |
| `FbxSkinData` | `FbxImporter` | `FbxSkinData()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 600 |
| `FieldIndex` | `UsdCrateFieldIndex` | `int FieldIndex` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 135 |
| `FilePath` | `ImportTask` | `string FilePath = string.Empty` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 90 |
| `FindChild` | `FbxImporter` | `FbxNode? FindChild(string name)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 153 |
| `FindChildren` | `FbxImporter` | `List<FbxNode> FindChildren(string name)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 161 |
| `FlipYAxis` | `ObjImportOptions` | `bool FlipYAxis = false` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 39 |
| `FlipZAxis` | `ObjImportOptions` | `bool FlipZAxis = false` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 42 |
| `Float` | `FbxBinaryTypeCodes` | `const char Float   = 'F';  // 32-bit float` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 87 |
| `Flush` | `XzStream` | `override void Flush()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 766 |
| `FooterCrc64` | `FbxBinaryParser` | `ulong FooterCrc64` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 134 |
| `FrameDelay` | `ImportedTexture` | `int FrameDelay = 100` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 94 |
| `FrameRate` | `InterchangeAnimationClip` | `float FrameRate = 30f` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 341 |
| `FromPlane` | `MeshSimplifier` | `static Quadric FromPlane(Vector3 p, Vector3 n)` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 93 |
| `GL_ARRAY_BUFFER` | `GltfConstants` | `const int GL_ARRAY_BUFFER = 34962` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 340 |
| `GL_BYTE` | `GltfConstants` | `const int GL_BYTE = 5120` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 333 |
| `GL_CLAMP_TO_EDGE` | `GltfConstants` | `const int GL_CLAMP_TO_EDGE = 33071` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 360 |
| `GL_ELEMENT_ARRAY_BUFFER` | `GltfConstants` | `const int GL_ELEMENT_ARRAY_BUFFER = 34963` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 341 |
| `GL_FLOAT` | `GltfConstants` | `const int GL_FLOAT = 5126` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 338 |
| `GL_LINEAR` | `GltfConstants` | `const int GL_LINEAR = 9729` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 353 |
| `GL_LINEAR_MIPMAP_LINEAR` | `GltfConstants` | `const int GL_LINEAR_MIPMAP_LINEAR = 9987` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 357 |
| `GL_LINEAR_MIPMAP_NEAREST` | `GltfConstants` | `const int GL_LINEAR_MIPMAP_NEAREST = 9985` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 355 |
| `GL_LINES` | `GltfConstants` | `const int GL_LINES = 1` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 344 |
| `GL_LINE_LOOP` | `GltfConstants` | `const int GL_LINE_LOOP = 2` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 345 |
| `GL_LINE_STRIP` | `GltfConstants` | `const int GL_LINE_STRIP = 3` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 346 |
| `GL_MIRRORED_REPEAT` | `GltfConstants` | `const int GL_MIRRORED_REPEAT = 33648` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 361 |
| `GL_NEAREST` | `GltfConstants` | `const int GL_NEAREST = 9728` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 352 |
| `GL_NEAREST_MIPMAP_LINEAR` | `GltfConstants` | `const int GL_NEAREST_MIPMAP_LINEAR = 9986` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 356 |
| `GL_NEAREST_MIPMAP_NEAREST` | `GltfConstants` | `const int GL_NEAREST_MIPMAP_NEAREST = 9984` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 354 |
| `GL_POINTS` | `GltfConstants` | `const int GL_POINTS = 0` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 343 |
| `GL_REPEAT` | `GltfConstants` | `const int GL_REPEAT = 10497` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 362 |
| `GL_SHORT` | `GltfConstants` | `const int GL_SHORT = 5122` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 335 |
| `GL_TRIANGLES` | `GltfConstants` | `const int GL_TRIANGLES = 4` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 347 |
| `GL_TRIANGLE_FAN` | `GltfConstants` | `const int GL_TRIANGLE_FAN = 6` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 349 |
| `GL_TRIANGLE_STRIP` | `GltfConstants` | `const int GL_TRIANGLE_STRIP = 5` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 348 |
| `GL_UNSIGNED_BYTE` | `GltfConstants` | `const int GL_UNSIGNED_BYTE = 5121` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 334 |
| `GL_UNSIGNED_INT` | `GltfConstants` | `const int GL_UNSIGNED_INT = 5125` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 337 |
| `GL_UNSIGNED_SHORT` | `GltfConstants` | `const int GL_UNSIGNED_SHORT = 5123` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 336 |
| `GenerateLOD` | `GltfImportOptions` | `bool GenerateLOD = false` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 73 |
| `GenerateLODChain` | `MeshSimplifier` | `List<InterchangeMesh> GenerateLODChain(InterchangeMesh inputMesh,` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 226 |
| `GenerateLODChain` | `MeshSimplifierFactory` | `static List<InterchangeMesh> GenerateLODChain(InterchangeMesh mesh,` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 597 |
| `GenerateMipmaps` | `TextureImportOptions` | `bool GenerateMipmaps = true` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 114 |
| `GenerateNormals` | `GltfImportOptions` | `bool GenerateNormals = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 46 |
| `GenerateNormals` | `ObjImportOptions` | `bool GenerateNormals = true` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 45 |
| `GenerateNormals` | `PlyImportOptions` | `bool GenerateNormals = true` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 46 |
| `GenerateNormals` | `UsdAdvancedImportOptions` | `bool GenerateNormals = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 283 |
| `GenerateTangents` | `GltfImportOptions` | `bool GenerateTangents = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 49 |
| `GenerateTangents` | `ObjImportOptions` | `bool GenerateTangents = true` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 48 |
| `GenerateTangents` | `UsdAdvancedImportOptions` | `bool GenerateTangents = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 286 |
| `GenerateThumbnail` | `TextureImportOptions` | `bool GenerateThumbnail = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 135 |
| `GenerateUVs` | `StlImportOptions` | `bool GenerateUVs = false` | `YamaEngine/Assets/Importers/STLImporter.cs` | 39 |
| `Generator` | `GltfAsset` | `string Generator = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 122 |
| `GetComponentTypeSize` | `GltfConstants` | `static int GetComponentTypeSize(int componentType)` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 365 |
| `GetComponentsCount` | `GltfConstants` | `static int GetComponentsCount(string type)` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 380 |
| `GetHashCode` | `Vector3EqualityComparer` | `int GetHashCode(Vector3 v)` | `YamaEngine/Assets/Importers/STLImporter.cs` | 592 |
| `GetStats` | `AssetImportManager` | `ImportManagerStats GetStats()` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 591 |
| `GlTFImporter` | `GlTFImporter` | `GlTFImporter(string filePath)` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 436 |
| `GlossinessFactor` | `GltfPbrSpecularGlossiness` | `float? GlossinessFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 200 |
| `GltfImportProgressCallback` | `GltfImportOptions` | `delegate void GltfImportProgressCallback(float progress, string message)` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 89 |
| `HDRPixelData` | `ImportedTexture` | `float[]? HDRPixelData` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 73 |
| `HasAlpha` | `ImportedTexture` | `bool HasAlpha = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 76 |
| `HasColor` | `PlyVertex` | `bool HasColor` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 111 |
| `HasMipmaps` | `ImportedTexture` | `bool HasMipmaps = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 79 |
| `HasNormal` | `PlyVertex` | `bool HasNormal` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 109 |
| `HasNormals` | `ObjFace` | `bool HasNormals` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 83 |
| `HasPosition` | `PlyVertex` | `bool HasPosition` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 108 |
| `HasTexCoords` | `ObjFace` | `bool HasTexCoords` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 82 |
| `HasTimeSamples` | `UsdAttribute` | `bool HasTimeSamples` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 355 |
| `HasUV` | `PlyVertex` | `bool HasUV` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 110 |
| `Header` | `UsdCrateData` | `UsdCrateHeader Header` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 80 |
| `Height` | `ImportedTexture` | `int Height` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 58 |
| `ID` | `FbxImporter` | `long? LinkId;       // 骨骼节点 ID` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 585 |
| `ID` | `FbxImporter` | `long? SkinId;       // 所属蒙皮 ID` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 586 |
| `ID` | `FbxImporter` | `long? GeometryId; // 蒙皮的网格 ID` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 598 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 535 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 553 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 568 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 583 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 596 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 605 |
| `Id` | `FbxImporter` | `long Id` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 614 |
| `Import` | `AlembicImporter` | `InterchangeScene Import(AbcImportOptions? options = null)` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 169 |
| `Import` | `AlembicImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 964 |
| `Import` | `AnimationImporter` | `InterchangeScene Import(AnimationImportOptions? options = null)` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 137 |
| `Import` | `AnimationImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 1250 |
| `Import` | `AudioImporter` | `ImportedAudio Import(string filePath, AudioImportOptions? options = null)` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 179 |
| `Import` | `FbxImporter` | `InterchangeScene Import()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 43 |
| `Import` | `FbxImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 156 |
| `Import` | `FbxImporterFactory` | `static InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 1588 |
| `Import` | `GlTFImporter` | `InterchangeScene Import(GltfImportOptions? options = null,` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 442 |
| `Import` | `GlTFImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 2298 |
| `Import` | `OBJImporter` | `InterchangeScene Import(ObjImportOptions? options = null)` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 150 |
| `Import` | `OBJImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 872 |
| `Import` | `PLYImporter` | `InterchangeScene Import(PlyImportOptions? options = null)` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 153 |
| `Import` | `PLYImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 943 |
| `Import` | `STLImporter` | `InterchangeScene Import(StlImportOptions? options = null)` | `YamaEngine/Assets/Importers/STLImporter.cs` | 109 |
| `Import` | `STLImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/STLImporter.cs` | 613 |
| `Import` | `TextureImporter` | `ImportedTexture Import(string filePath, TextureImportOptions? options = null)` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 256 |
| `Import` | `USDImporterAdvanced` | `InterchangeScene Import(UsdAdvancedImportOptions? options = null)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 420 |
| `Import` | `USDImporterAdvancedAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 1648 |
| `Import` | `UsdImporter` | `InterchangeScene Import()` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 60 |
| `Import` | `UsdImporterAdapter` | `InterchangeScene Import(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 168 |
| `ImportAnimations` | `GltfImportOptions` | `bool ImportAnimations = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 58 |
| `ImportBatch` | `AudioImporter` | `List<ImportedAudio> ImportBatch(IEnumerable<string> filePaths,` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 208 |
| `ImportBatch` | `TextureImporter` | `List<ImportedTexture> ImportBatch(IEnumerable<string> filePaths,` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 291 |
| `ImportCameras` | `GltfImportOptions` | `bool ImportCameras = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 67 |
| `ImportCameras` | `UsdAdvancedImportOptions` | `bool ImportCameras = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 259 |
| `ImportColors` | `PlyImportOptions` | `bool ImportColors = true` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 37 |
| `ImportCurves` | `AbcImportOptions` | `bool ImportCurves = false` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 72 |
| `ImportDirectory` | `AssetImportManager` | `List<ImportTask> ImportDirectory(string directoryPath, bool recursive = true,` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 463 |
| `ImportFile` | `AssetImportManager` | `ImportResult ImportFile(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 331 |
| `ImportFileAsync` | `AssetImportManager` | `Task<ImportResult> ImportFileAsync(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 417 |
| `ImportLights` | `GltfImportOptions` | `bool ImportLights = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 70 |
| `ImportLights` | `UsdAdvancedImportOptions` | `bool ImportLights = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 262 |
| `ImportMaterials` | `UsdAdvancedImportOptions` | `bool ImportMaterials = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 256 |
| `ImportMorphTargets` | `GltfImportOptions` | `bool ImportMorphTargets = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 64 |
| `ImportNormals` | `AbcImportOptions` | `bool ImportNormals = true` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 63 |
| `ImportNormals` | `PlyImportOptions` | `bool ImportNormals = true` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 40 |
| `ImportPoints` | `AbcImportOptions` | `bool ImportPoints = true` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 69 |
| `ImportSkeletons` | `UsdAdvancedImportOptions` | `bool ImportSkeletons = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 265 |
| `ImportSkins` | `GltfImportOptions` | `bool ImportSkins = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 61 |
| `ImportTimeSamples` | `UsdAdvancedImportOptions` | `bool ImportTimeSamples = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 268 |
| `ImportUVs` | `AbcImportOptions` | `bool ImportUVs = true` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 66 |
| `ImportUVs` | `PlyImportOptions` | `bool ImportUVs = true` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 43 |
| `Index` | `GltfTextureInfo` | `int Index` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 206 |
| `Indices` | `GltfPrimitive` | `int? Indices` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 158 |
| `Indices` | `PlyFace` | `int[] Indices` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 117 |
| `Influences` | `InterchangeVertexWeight` | `int Influences` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 200 |
| `Input` | `GltfAnimationSampler` | `int Input` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 298 |
| `Int16` | `FbxBinaryTypeCodes` | `const char Int16   = 'Y';  // 16-bit integer` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 84 |
| `Int32` | `FbxBinaryTypeCodes` | `const char Int32   = 'I';  // 32-bit integer` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 85 |
| `Int64` | `FbxBinaryTypeCodes` | `const char Int64   = 'L';  // 64-bit integer` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 86 |
| `InterchangeVertexWeight` | `InterchangeVertexWeight` | `InterchangeVertexWeight(int b0, float w0)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 213 |
| `InterchangeVertexWeight` | `InterchangeVertexWeight` | `InterchangeVertexWeight(int b0, float w0, int b1, float w1)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 214 |
| `InterchangeVertexWeight` | `InterchangeVertexWeight` | `InterchangeVertexWeight(int b0, float w0, int b1, float w1, int b2, float w2)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 216 |
| `InterchangeVertexWeight` | `InterchangeVertexWeight` | `InterchangeVertexWeight(int b0, float w0, int b1, float w1, int b2, float w2, int b3, float w3)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 218 |
| `Interpolation` | `GltfAnimationSampler` | `string Interpolation = "LINEAR"; // LINEAR/STEP/CUBICSPLINE` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 300 |
| `Interpolation` | `UsdAttribute` | `UsdInterpolation Interpolation = UsdInterpolation.Constant` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 352 |
| `InverseBindMatrices` | `GltfSkin` | `int? InverseBindMatrices` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 271 |
| `InverseBindPose` | `InterchangeBone` | `Matrix4x4 InverseBindPose = Matrix4x4.Identity` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 322 |
| `IsActive` | `UsdPrimNode` | `bool IsActive = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 343 |
| `IsAnimated` | `ImportedTexture` | `bool IsAnimated = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 88 |
| `IsArray` | `FbxBinaryProperty` | `bool IsArray` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 66 |
| `IsBinaryFbx` | `FbxBinaryParser` | `static bool IsBinaryFbx(string filePath)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 701 |
| `IsBindPose` | `FbxImporter` | `bool IsBindPose` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 607 |
| `IsCached` | `AssetImportManager` | `bool IsCached(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 580 |
| `IsCubemap` | `ImportedTexture` | `bool IsCubemap = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 85 |
| `IsEndSite` | `BvhNode` | `bool IsEndSite = false` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 109 |
| `IsFloat` | `ImportedAudio` | `bool IsFloat` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 79 |
| `IsFormatSupported` | `AssetImportManager` | `bool IsFormatSupported(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 318 |
| `IsHDR` | `ImportedTexture` | `bool IsHDR = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 70 |
| `IsInstance` | `UsdPrimNode` | `bool IsInstance = false` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 344 |
| `IsList` | `PlyProperty` | `bool IsList` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 90 |
| `IsSeamlessLoop` | `ImportedAudio` | `bool IsSeamlessLoop` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 91 |
| `IsTransformNode` | `InterchangeNode` | `bool IsTransformNode` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 135 |
| `IsUsdCrate` | `UsdCrateParser` | `static bool IsUsdCrate(string filePath)` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 689 |
| `KHR_lights_punctual` | `GltfNode` | `int? Light; // KHR_lights_punctual` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 145 |
| `KHR_materials_pbrSpecularGlossiness` | `GltfMaterial` | `GltfPbrSpecularGlossiness? PbrSpecularGlossiness; // KHR_materials_pbrSpecularGlossiness` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 174 |
| `KHR_texture_basisu` | `GltfTexture` | `int? BasisuSource; // KHR_texture_basisu` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 218 |
| `KeepPSDLayers` | `TextureImportOptions` | `bool KeepPSDLayers = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 141 |
| `KeyTimes` | `FbxImporter` | `float[] KeyTimes` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 616 |
| `KeyValues` | `FbxImporter` | `float[] KeyValues` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 617 |
| `Length` | `XzStream` | `override long Length` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 756 |
| `ListCountType` | `PlyProperty` | `PlyDataType ListCountType` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 88 |
| `ListElementType` | `PlyProperty` | `PlyDataType ListElementType` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 89 |
| `LoadPayloads` | `UsdAdvancedImportOptions` | `bool LoadPayloads = true` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 280 |
| `LocalPosition` | `InterchangeBone` | `Vector3 LocalPosition` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 312 |
| `LocalRotation` | `InterchangeBone` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 314 |
| `LocalScale` | `InterchangeBone` | `Vector3 LocalScale = Vector3.One` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 316 |
| `LocalTransform` | `InterchangeNode` | `Matrix4x4 LocalTransform = Matrix4x4.Identity` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 94 |
| `Loop` | `AnimationSplitRange` | `bool Loop = false` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 80 |
| `LoopDetectionThreshold` | `AnimationImportOptions` | `float LoopDetectionThreshold = 0.01f` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 59 |
| `LoopDetectionThreshold` | `AudioImportOptions` | `float LoopDetectionThreshold = 0.001f` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 132 |
| `LoopEnd` | `ImportedAudio` | `int? LoopEnd` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 88 |
| `LoopStart` | `ImportedAudio` | `int? LoopStart` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 85 |
| `MagFilter` | `GltfSampler` | `int MagFilter = 9729; // LINEAR` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 231 |
| `Magic` | `UsdCrateHeader` | `string Magic` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 31 |
| `Material` | `GltfPrimitive` | `int? Material` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 159 |
| `MaterialCount` | `ImportResult` | `int MaterialCount` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 60 |
| `MaterialIndex` | `ObjFace` | `int MaterialIndex` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 79 |
| `MaterialIndices` | `FbxImporter` | `int[] MaterialIndices` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 548 |
| `MaterialMappingMode` | `FbxImporter` | `int MaterialMappingMode` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 546 |
| `Matrix` | `GltfNode` | `string Matrix = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 144 |
| `Max` | `GltfAccessor` | `float[]? Max` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 263 |
| `MaxConcurrentImports` | `AssetImportManager` | `int MaxConcurrentImports = 4` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 211 |
| `MaxCost` | `SimplificationConfig` | `double MaxCost = 1e10` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 65 |
| `MaxSize` | `TextureImportOptions` | `int MaxSize = 0` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 120 |
| `MaxTextureSize` | `GltfImportOptions` | `int MaxTextureSize = 0` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 79 |
| `MergeDuplicateVertices` | `StlImportOptions` | `bool MergeDuplicateVertices = true` | `YamaEngine/Assets/Importers/STLImporter.cs` | 33 |
| `MergePrimitives` | `GltfImportOptions` | `bool MergePrimitives = false` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 52 |
| `MergeSameMaterial` | `ObjImportOptions` | `bool MergeSameMaterial = true` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 51 |
| `Mesh` | `GltfNode` | `int? Mesh` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 136 |
| `MeshCount` | `ImportResult` | `int MeshCount` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 57 |
| `MeshIndex` | `InterchangeNode` | `int MeshIndex = -1` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 123 |
| `Message` | `ImportTask` | `string Message = string.Empty` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 99 |
| `Metallic` | `InterchangeMaterial` | `float Metallic = 0f` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 260 |
| `MetallicFactor` | `GltfPbrMetallicRoughness` | `float? MetallicFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 190 |
| `MetallicRoughnessTexture` | `GltfPbrMetallicRoughness` | `int? MetallicRoughnessTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 192 |
| `MetallicTexturePath` | `InterchangeMaterial` | `string MetallicTexturePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 278 |
| `MimeType` | `GltfImage` | `string MimeType = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 225 |
| `Min` | `GltfAccessor` | `float[]? Min` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 264 |
| `MinFilter` | `GltfSampler` | `int MinFilter = 9987; // LINEAR_MIPMAP_LINEAR` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 232 |
| `MinVersion` | `GltfAsset` | `string MinVersion = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 124 |
| `MipmapFilter` | `TextureImportOptions` | `MipmapFilter MipmapFilter = MipmapFilter.Box` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 117 |
| `Mode` | `GltfPrimitive` | `int Mode = 4; // TRIANGLES` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 160 |
| `Name` | `AbcObjectNode` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 103 |
| `Name` | `AnimationSplitRange` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 77 |
| `Name` | `BvhNode` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 104 |
| `Name` | `FbxBinaryNode` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 36 |
| `Name` | `FbxImporter` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 149 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 536 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 554 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 569 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 584 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 597 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 606 |
| `Name` | `FbxImporter` | `string Name` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 615 |
| `Name` | `GltfAccessor` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 266 |
| `Name` | `GltfAnimation` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 281 |
| `Name` | `GltfBuffer` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 242 |
| `Name` | `GltfBufferView` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 253 |
| `Name` | `GltfCamera` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 305 |
| `Name` | `GltfImage` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 226 |
| `Name` | `GltfMaterial` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 172 |
| `Name` | `GltfMesh` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 150 |
| `Name` | `GltfNode` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 135 |
| `Name` | `GltfSampler` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 235 |
| `Name` | `GltfScene` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 130 |
| `Name` | `GltfSkin` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 274 |
| `Name` | `GltfTexture` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 217 |
| `Name` | `ImportedAudio` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 55 |
| `Name` | `ImportedTexture` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 46 |
| `Name` | `InterchangeAnimationClip` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 335 |
| `Name` | `InterchangeBone` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 303 |
| `Name` | `InterchangeMaterial` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 245 |
| `Name` | `InterchangeMesh` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 148 |
| `Name` | `InterchangeNode` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 91 |
| `Name` | `InterchangeScene` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 31 |
| `Name` | `PlyElement` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 96 |
| `Name` | `PlyProperty` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 85 |
| `Name` | `UsdAttribute` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 350 |
| `Name` | `UsdPrimNode` | `string Name = string.Empty` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 335 |
| `NameTokenIndex` | `UsdCrateField` | `int NameTokenIndex` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 105 |
| `NewGuid` | `ImportTask` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 87 |
| `Node` | `GltfAnimationTarget` | `int Node` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 292 |
| `NodeId` | `InterchangeMesh` | `string NodeId = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 151 |
| `Nodes` | `InterchangeScene` | `Dictionary<string, InterchangeNode> Nodes` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 60 |
| `Normal` | `PlyVertex` | `Vector3 Normal` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 105 |
| `Normal` | `StlTriangle` | `Vector3 Normal` | `YamaEngine/Assets/Importers/STLImporter.cs` | 78 |
| `NormalIndices` | `ObjFace` | `int[] NormalIndices` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 78 |
| `NormalMap` | `FbxImporter` | `float[] NormalMap` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 563 |
| `NormalMappingMode` | `FbxImporter` | `int NormalMappingMode` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 544 |
| `NormalTexture` | `GltfMaterial` | `int? NormalTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 176 |
| `NormalTexturePath` | `InterchangeMaterial` | `string NormalTexturePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 272 |
| `NormalWeight` | `SimplificationConfig` | `float NormalWeight = 1.0f` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 59 |
| `Normalize` | `AudioImportOptions` | `bool Normalize = false` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 120 |
| `Normalize` | `InterchangeVertexWeight` | `InterchangeVertexWeight Normalize()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 222 |
| `NormalizeMode` | `AudioImportOptions` | `NormalizeMode NormalizeMode = NormalizeMode.Peak` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 123 |
| `NormalizeTargetLevel` | `AudioImportOptions` | `float NormalizeTargetLevel = -1.0f` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 126 |
| `Normalized` | `GltfAccessor` | `bool Normalized = false` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 265 |
| `Normals` | `AbcMeshSample` | `Vector3[] Normals = Array.Empty<Vector3>()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 127 |
| `Normals` | `FbxImporter` | `float[] Normals` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 539 |
| `NumberValue` | `FbxImporter` | `double NumberValue` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 226 |
| `OBJImporter` | `OBJImporter` | `OBJImporter(string filePath)` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 144 |
| `OcclusionTexture` | `GltfMaterial` | `int? OcclusionTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 177 |
| `OcclusionTexturePath` | `InterchangeMaterial` | `string OcclusionTexturePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 284 |
| `Offset` | `BvhNode` | `Vector3 Offset` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 105 |
| `Offset` | `GltfTextureInfo` | `float[]? Offset` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 209 |
| `Offset` | `UsdCrateSection` | `long Offset` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 64 |
| `OnCompleted` | `ImportTask` | `event Action<ImportTask>? OnCompleted` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 111 |
| `OnImportError` | `AssetImportManager` | `event Action<string, Exception>? OnImportError` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 227 |
| `OnLog` | `AssetImportManager` | `event Action<string>? OnLog` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 230 |
| `OnProgress` | `ImportTask` | `event Action<ImportTask, float, string>? OnProgress` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 108 |
| `OnTaskCompleted` | `AssetImportManager` | `event Action<ImportTask>? OnTaskCompleted` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 224 |
| `OnTaskProgress` | `AssetImportManager` | `event Action<ImportTask, float, string>? OnTaskProgress` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 221 |
| `Opacity` | `InterchangeMaterial` | `float Opacity = 1f` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 263 |
| `OptimalPosition` | `MeshSimplifier` | `Vector3 OptimalPosition` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 132 |
| `OptimizeMesh` | `GltfImportOptions` | `bool OptimizeMesh = true` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 55 |
| `OptimizeStaticMesh` | `AbcImportOptions` | `bool OptimizeStaticMesh = true` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 54 |
| `Orthographic` | `GltfCamera` | `GltfCameraOrthographic? Orthographic` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 308 |
| `Output` | `GltfAnimationSampler` | `int Output` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 299 |
| `PLYImporter` | `PLYImporter` | `PLYImporter(string filePath)` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 147 |
| `PSDLayerIndex` | `TextureImportOptions` | `int PSDLayerIndex = -1` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 144 |
| `ParentId` | `FbxImporter` | `long? ParentId` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 570 |
| `ParentIndex` | `InterchangeBone` | `int ParentIndex = -1` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 309 |
| `ParentName` | `InterchangeBone` | `string ParentName = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 306 |
| `Parse` | `FbxBinaryParser` | `void Parse()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 143 |
| `Parse` | `FbxImporter` | `List<FbxNode> Parse()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 356 |
| `Parse` | `UsdCrateParser` | `void Parse()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 163 |
| `Path` | `AbcObjectNode` | `string Path = string.Empty` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 104 |
| `Path` | `GltfAnimationTarget` | `string Path = ""; // translation/rotation/scale/weights` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 293 |
| `Path` | `UsdPrimNode` | `string Path = string.Empty` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 334 |
| `PathIndex` | `UsdCrateSpec` | `int PathIndex` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 123 |
| `PbrMetallicRoughness` | `GltfMaterial` | `GltfPbrMetallicRoughness? PbrMetallicRoughness` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 173 |
| `PendingTasks` | `ImportManagerStats` | `int PendingTasks` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 641 |
| `Perspective` | `GltfCamera` | `GltfCameraPerspective? Perspective` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 307 |
| `PixelData` | `ImportedTexture` | `byte[]? PixelData` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 61 |
| `PolygonVertexIndex` | `FbxImporter` | `int[] PolygonVertexIndex` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 538 |
| `Position` | `PlyVertex` | `Vector3 Position` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 104 |
| `Position` | `XzStream` | `override long Position` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 757 |
| `PositionIndices` | `ObjFace` | `int[] PositionIndices` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 76 |
| `Positions` | `AbcMeshSample` | `Vector3[] Positions = Array.Empty<Vector3>()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 126 |
| `PowerOfTwo` | `TextureImportOptions` | `bool PowerOfTwo = false` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 123 |
| `Progress` | `ImportTask` | `float Progress` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 96 |
| `ProgressCallback` | `SimplificationConfig` | `Action<float, string>? ProgressCallback` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 68 |
| `ProtectBoundary` | `SimplificationConfig` | `bool ProtectBoundary = true` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 62 |
| `Raw` | `FbxBinaryTypeCodes` | `const char Raw     = 'R';  // raw binary` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 90 |
| `Read` | `XzStream` | `override int Read(byte[] buffer, int offset, int count)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 759 |
| `ReadVersion` | `FbxBinaryParser` | `static int ReadVersion(string filePath)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 721 |
| `RecalculateNormals` | `StlImportOptions` | `bool RecalculateNormals = false` | `YamaEngine/Assets/Importers/STLImporter.cs` | 36 |
| `RegisterImporter` | `AssetImportManager` | `void RegisterImporter(IAssetImporter importer)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 244 |
| `RegisterMagic` | `AssetImportManager` | `void RegisterMagic(string magic, string formatKey)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 256 |
| `RegisteredImporters` | `ImportManagerStats` | `int RegisteredImporters` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 635 |
| `RemoveFromCache` | `AssetImportManager` | `void RemoveFromCache(string filePath)` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 573 |
| `ResampleQuality` | `AudioImportOptions` | `ResampleQuality ResampleQuality = ResampleQuality.Cubic` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 117 |
| `ResizeMode` | `TextureImportOptions` | `TextureResizeMode ResizeMode = TextureResizeMode.Scale` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 126 |
| `Result` | `ImportTask` | `ImportResult? Result` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 102 |
| `RetargetMapping` | `AnimationImportOptions` | `Dictionary<string, string>? RetargetMapping = null` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 65 |
| `RootBoneName` | `AnimationImportOptions` | `string RootBoneName = "Root"` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 53 |
| `RootNodes` | `FbxBinaryParser` | `List<FbxBinaryNode> RootNodes` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 131 |
| `Rotation` | `FbxImporter` | `double[] Rotation` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 572 |
| `Rotation` | `GltfNode` | `float[]? Rotation` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 141 |
| `Rotation` | `GltfTextureInfo` | `float[]? Rotation` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 210 |
| `Rotation` | `InterchangeNode` | `Quaternion Rotation` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 100 |
| `RotationOffset` | `FbxImporter` | `double[] RotationOffset` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 574 |
| `RotationPivot` | `FbxImporter` | `double[] RotationPivot` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 575 |
| `Roughness` | `InterchangeMaterial` | `float Roughness = 0.5f` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 257 |
| `RoughnessFactor` | `GltfPbrMetallicRoughness` | `float? RoughnessFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 191 |
| `RoughnessTexturePath` | `InterchangeMaterial` | `string RoughnessTexturePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 275 |
| `RuntimeCompression` | `AudioImportOptions` | `AudioCompression RuntimeCompression = AudioCompression.None` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 135 |
| `STLImporter` | `STLImporter` | `STLImporter(string filePath)` | `YamaEngine/Assets/Importers/STLImporter.cs` | 103 |
| `SampleCount` | `ImportedAudio` | `long SampleCount` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 73 |
| `SampleInterval` | `AbcImportOptions` | `double SampleInterval = 0` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 51 |
| `SampleRate` | `ImportedAudio` | `int SampleRate` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 64 |
| `Sampler` | `GltfAnimationChannel` | `int Sampler` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 286 |
| `Sampler` | `GltfTexture` | `int? Sampler` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 216 |
| `Samples` | `ImportedAudio` | `float[]? Samples` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 82 |
| `ScalarValue` | `FbxBinaryProperty` | `object? ScalarValue` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 60 |
| `Scale` | `AbcImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 39 |
| `Scale` | `AnimationImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 71 |
| `Scale` | `FbxImporter` | `double[] Scale` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 573 |
| `Scale` | `GltfImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 40 |
| `Scale` | `GltfNode` | `float[]? Scale` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 142 |
| `Scale` | `GltfTextureInfo` | `float Scale = 1.0f; // KHR_texture_transform` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 208 |
| `Scale` | `InterchangeNode` | `Vector3 Scale` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 110 |
| `Scale` | `ObjImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 36 |
| `Scale` | `PlyImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 34 |
| `Scale` | `StlImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/STLImporter.cs` | 30 |
| `Scale` | `UsdAdvancedImportOptions` | `float Scale = 1.0f` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 250 |
| `ScalingOffset` | `FbxImporter` | `double[] ScalingOffset` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 576 |
| `ScalingPivot` | `FbxImporter` | `double[] ScalingPivot` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 577 |
| `Scene` | `AlembicImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 160 |
| `Scene` | `AnimationImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 128 |
| `Scene` | `FbxImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 34 |
| `Scene` | `GlTFImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 433 |
| `Scene` | `GltfDocument` | `int? Scene = 0` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 112 |
| `Scene` | `ImportResult` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 48 |
| `Scene` | `OBJImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 141 |
| `Scene` | `PLYImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 144 |
| `Scene` | `STLImporter` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/STLImporter.cs` | 100 |
| `Scene` | `USDImporterAdvanced` | `InterchangeScene? Scene` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 385 |
| `Scene` | `UsdImporter` | `InterchangeScene Scene` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 45 |
| `SchemaType` | `AbcObjectNode` | `AbcSchemaType SchemaType = AbcSchemaType.Unknown` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 105 |
| `Seek` | `XzStream` | `override long Seek(long offset, SeekOrigin origin)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 767 |
| `SetLength` | `XzStream` | `override void SetLength(long value)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 768 |
| `ShadingModel` | `FbxImporter` | `string ShadingModel` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 555 |
| `ShadingModel` | `InterchangeMaterial` | `string ShadingModel = "PBR"` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 290 |
| `Shininess` | `FbxImporter` | `float Shininess` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 561 |
| `Simplify` | `MeshSimplifier` | `InterchangeMesh Simplify(InterchangeMesh inputMesh, int targetTriangleCount,` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 160 |
| `Simplify` | `MeshSimplifier` | `InterchangeMesh Simplify(InterchangeMesh inputMesh, float ratio,` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 213 |
| `Simplify` | `MeshSimplifierFactory` | `static InterchangeMesh Simplify(InterchangeMesh mesh, int targetTriangleCount,` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 583 |
| `Simplify` | `MeshSimplifierFactory` | `static InterchangeMesh Simplify(InterchangeMesh mesh, float ratio,` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 590 |
| `Size` | `UsdCrateSection` | `long Size` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 66 |
| `Skeleton` | `GltfSkin` | `int? Skeleton` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 272 |
| `Skin` | `GltfNode` | `int? Skin` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 137 |
| `SmoothGroup` | `ObjFace` | `int SmoothGroup` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 80 |
| `Source` | `GltfTexture` | `int? Source` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 215 |
| `SourceFilePath` | `ImportResult` | `string SourceFilePath = string.Empty` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 42 |
| `SourceFilePath` | `InterchangeScene` | `string SourceFilePath = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 34 |
| `SourceFormat` | `ImportedAudio` | `string SourceFormat = string.Empty` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 61 |
| `SourceFormat` | `ImportedTexture` | `string SourceFormat = string.Empty` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 52 |
| `SourceFormat` | `InterchangeScene` | `string SourceFormat = string.Empty` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 37 |
| `SourcePath` | `ImportedAudio` | `string SourcePath = string.Empty` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 58 |
| `SourcePath` | `ImportedTexture` | `string SourcePath = string.Empty` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 49 |
| `SourceUnit` | `StlImportOptions` | `StlUnitType SourceUnit = StlUnitType.Millimeter` | `YamaEngine/Assets/Importers/STLImporter.cs` | 45 |
| `SpecIndex` | `UsdCrateFieldIndex` | `int SpecIndex` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 133 |
| `SpecType` | `UsdCrateSpec` | `int SpecType` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 120 |
| `Specular` | `FbxImporter` | `float[] Specular` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 559 |
| `SpecularFactor` | `GltfPbrSpecularGlossiness` | `float[]? SpecularFactor` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 199 |
| `SpecularGlossinessTexture` | `GltfPbrSpecularGlossiness` | `int? SpecularGlossinessTexture` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 201 |
| `SplitByGroup` | `ObjImportOptions` | `bool SplitByGroup = false` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 60 |
| `SplitByObject` | `ObjImportOptions` | `bool SplitByObject = false` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 57 |
| `SplitRanges` | `AnimationImportOptions` | `List<AnimationSplitRange>? SplitRanges = null` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 62 |
| `StartTime` | `AbcImportOptions` | `double? StartTime = null` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 45 |
| `StartTime` | `AnimationSplitRange` | `float StartTime` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 78 |
| `State` | `ImportTask` | `ImportTaskState State = ImportTaskState.Pending` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 93 |
| `Status` | `ImportResult` | `ImportResultStatus Status` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 45 |
| `SupportedExtensions` | `AlembicImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 961 |
| `SupportedExtensions` | `AnimationImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 1247 |
| `SupportedExtensions` | `FbxImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 154 |
| `SupportedExtensions` | `GlTFImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 2295 |
| `SupportedExtensions` | `OBJImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 869 |
| `SupportedExtensions` | `PLYImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 940 |
| `SupportedExtensions` | `STLImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/STLImporter.cs` | 610 |
| `SupportedExtensions` | `USDImporterAdvancedAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 1645 |
| `SupportedExtensions` | `UsdImporterAdapter` | `IEnumerable<string> SupportedExtensions` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 166 |
| `Tangents` | `FbxImporter` | `float[] Tangents` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 541 |
| `Target` | `GltfBufferView` | `int? Target` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 252 |
| `TargetBitsPerSample` | `AudioImportOptions` | `int TargetBitsPerSample = 0` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 114 |
| `TargetChannels` | `AudioImportOptions` | `int TargetChannels = 0` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 111 |
| `TargetFrameRate` | `AnimationImportOptions` | `float TargetFrameRate = 30f` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 41 |
| `TargetRatio` | `SimplificationConfig` | `float TargetRatio = 0.5f` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 50 |
| `TargetSampleRate` | `AudioImportOptions` | `int TargetSampleRate = 0` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 108 |
| `TargetTriangleCount` | `SimplificationConfig` | `int? TargetTriangleCount` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 53 |
| `TargetUnit` | `StlImportOptions` | `StlUnitType TargetUnit = StlUnitType.Meter` | `YamaEngine/Assets/Importers/STLImporter.cs` | 48 |
| `TexCoord` | `GltfTextureInfo` | `int TexCoord` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 207 |
| `TexCoordIndices` | `ObjFace` | `int[] TexCoordIndices` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 77 |
| `Text` | `FbxImporter` | `string Text` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 225 |
| `TextureType` | `TextureImportOptions` | `TextureType TextureType = TextureType.Default` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 111 |
| `ThumbnailSize` | `TextureImportOptions` | `int ThumbnailSize = 128` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 138 |
| `Time` | `AbcTimeSample` | `double Time` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 114 |
| `TimeCode` | `UsdAdvancedImportOptions` | `double? TimeCode = null` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 274 |
| `TimeSeconds` | `AbcTimeSample` | `double TimeSeconds` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 115 |
| `ToNodeContainer` | `InterchangeSceneBridge` | `static InterchangeBaseNodeContainer ToNodeContainer(InterchangeScene scene)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 390 |
| `ToString` | `FbxBinaryNode` | `override string ToString()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 44 |
| `ToString` | `FbxBinaryProperty` | `override string ToString()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 68 |
| `ToString` | `UsdCrateField` | `override string ToString()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 113 |
| `TocOffset` | `UsdCrateHeader` | `long TocOffset` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 35 |
| `Tokenize` | `FbxImporter` | `List<FbxToken> Tokenize()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 237 |
| `TotalTriangles` | `ImportResult` | `int TotalTriangles` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 66 |
| `TotalVertices` | `ImportResult` | `int TotalVertices` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 63 |
| `Translation` | `FbxImporter` | `double[] Translation` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 571 |
| `Translation` | `GltfNode` | `float[]? Translation` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 140 |
| `Translation` | `InterchangeNode` | `Vector3 Translation` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 97 |
| `Transparency` | `FbxImporter` | `float Transparency` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 562 |
| `TriangleCount` | `InterchangeMesh` | `int TriangleCount` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 178 |
| `Type` | `FbxImporter` | `FbxTokenType Type` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 224 |
| `Type` | `GltfAccessor` | `string Type = "SCALAR"; // SCALAR/VEC2/VEC3/VEC4/MAT2/MAT3/MAT4` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 262 |
| `Type` | `GltfCamera` | `string Type = "perspective"; // perspective/orthographic` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 306 |
| `Type` | `PlyProperty` | `PlyDataType Type` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 86 |
| `Type` | `UsdCrateSection` | `UsdCrateSectionType Type` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 62 |
| `Type` | `UsdPrimNode` | `UsdPrimType Type = UsdPrimType.Unknown` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 336 |
| `TypeCode` | `FbxBinaryProperty` | `char TypeCode` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 57 |
| `TypeName` | `UsdAttribute` | `string TypeName = string.Empty` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 351 |
| `USDImporterAdvanced` | `USDImporterAdvanced` | `USDImporterAdvanced(string filePath)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 414 |
| `UV` | `PlyVertex` | `Vector2 UV` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 106 |
| `UVMappingMode` | `FbxImporter` | `int UVMappingMode` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 545 |
| `UVMode` | `StlImportOptions` | `StlUVGenerationMode UVMode = StlUVGenerationMode.BoxProjection` | `YamaEngine/Assets/Importers/STLImporter.cs` | 42 |
| `UVWeight` | `SimplificationConfig` | `float UVWeight = 1.0f` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 56 |
| `UVs` | `AbcMeshSample` | `Vector2[] UVs = Array.Empty<Vector2>()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 128 |
| `UVs` | `FbxImporter` | `float[] UVs` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 540 |
| `Unlit` | `GltfMaterial` | `bool Unlit = false; // KHR_materials_unlit` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 182 |
| `Uri` | `GltfBuffer` | `string Uri = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 240 |
| `Uri` | `GltfImage` | `string Uri = string.Empty` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 223 |
| `UsdCrateParser` | `UsdCrateParser` | `UsdCrateParser(string filePath)` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 157 |
| `UsdImporter` | `UsdImporter` | `UsdImporter(string filePath)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 48 |
| `UseSmoothGroups` | `ObjImportOptions` | `bool UseSmoothGroups = true` | `YamaEngine/Assets/Importers/OBJImporter.cs` | 54 |
| `V0` | `StlTriangle` | `Vector3 V0` | `YamaEngine/Assets/Importers/STLImporter.cs` | 79 |
| `V1` | `MeshSimplifier` | `int V0, V1; // 顶点索引（V0 折叠到 V1）` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 130 |
| `V1` | `StlTriangle` | `Vector3 V1` | `YamaEngine/Assets/Importers/STLImporter.cs` | 80 |
| `V2` | `StlTriangle` | `Vector3 V2` | `YamaEngine/Assets/Importers/STLImporter.cs` | 81 |
| `Value` | `UsdAttribute` | `object? Value` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 353 |
| `Value` | `UsdCrateField` | `object? Value` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 111 |
| `ValueType` | `UsdCrateField` | `string ValueType = "unknown"` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 108 |
| `Version` | `FbxBinaryParser` | `int Version` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 128 |
| `Version` | `GltfAsset` | `string Version = "2.0"` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 121 |
| `Version` | `UsdCrateHeader` | `int Version` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 33 |
| `Vertices` | `FbxImporter` | `float[] Vertices` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 537 |
| `Weight3` | `InterchangeVertexWeight` | `float Weight0; public float Weight1; public float Weight2; public float Weight3` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 197 |
| `Weights` | `GltfMesh` | `float[]? Weights` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 152 |
| `Weights` | `GltfNode` | `float[]? Weights` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 143 |
| `Width` | `ImportedTexture` | `int Width` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 55 |
| `WrapS` | `GltfSampler` | `int WrapS = 10497;    // REPEAT` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 233 |
| `WrapT` | `GltfSampler` | `int WrapT = 10497;    // REPEAT` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 234 |
| `Write` | `XzStream` | `override void Write(byte[] buffer, int offset, int count)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 769 |
| `XMag` | `GltfCameraOrthographic` | `float XMag` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 321 |
| `XzStream` | `XzStream` | `XzStream(Stream inner)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 751 |
| `YFov` | `GltfCameraPerspective` | `float YFov` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 314 |
| `YMag` | `GltfCameraOrthographic` | `float YMag` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 322 |
| `ZFar` | `GltfCameraOrthographic` | `float ZFar` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 323 |
| `ZFar` | `GltfCameraPerspective` | `float ZFar = 0f` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 315 |
| `ZNear` | `GltfCameraOrthographic` | `float ZNear` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 324 |
| `ZNear` | `GltfCameraPerspective` | `float ZNear` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 316 |
| `b` | `MeshSimplifier` | `static Quadric operator +(Quadric a, Quadric b)` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 108 |
| `bool` | `FbxBinaryTypeCodes` | `const char Bool    = 'Z';  // bool (2014+)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 91 |
| `byte` | `FbxBinaryTypeCodes` | `const char Byte    = 'B';  // byte (uint8)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 82 |
| `char` | `FbxBinaryTypeCodes` | `const char Char    = 'C';  // char (int8 / bool)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 83 |
| `class` | `FbxImporter` | `T? GetProperty<T>(int index) where T : class` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 170 |
| `defaultValue` | `FbxImporter` | `T GetPropertyValue<T>(int index, T defaultValue = default!)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 176 |
| `double` | `FbxBinaryTypeCodes` | `const char Double_2= 'd';  // 64-bit double (lowercase D)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 94 |
| `float` | `FbxBinaryTypeCodes` | `const char Float_2 = 'f';  // 32-bit float (lowercase F)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 93 |
| `integer` | `FbxBinaryTypeCodes` | `const char Int64_2 = 'l';  // 64-bit integer (lowercase L)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 92 |
| `marker` | `FbxBinaryTypeCodes` | `const char ArrayStart = 'a'; // array start marker (internal)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 95 |
| `new` | `AbcObjectNode` | `Dictionary<string, object> Properties = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 106 |
| `new` | `AbcObjectNode` | `List<AbcObjectNode> Children = new()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 107 |
| `new` | `AbcObjectNode` | `List<AbcTimeSample> TimeSamples = new()` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 108 |
| `new` | `AbcTimeSample` | `Dictionary<string, object> Data = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 116 |
| `new` | `BvhNode` | `List<BvhNode> Children = new()` | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 110 |
| `new` | `FbxBinaryNode` | `List<FbxBinaryProperty> Properties = new()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 39 |
| `new` | `FbxBinaryNode` | `List<FbxBinaryNode> Children = new()` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 42 |
| `new` | `FbxImporter` | `List<object> Properties = new()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 150 |
| `new` | `FbxImporter` | `List<FbxNode> Children = new()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 151 |
| `new` | `FbxImporter` | `List<int> Indices = new()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 589 |
| `new` | `FbxImporter` | `List<double> Weights = new()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 590 |
| `new` | `FbxImporter` | `List<long> ClusterIds = new()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 599 |
| `new` | `FbxImporter` | `List<(long NodeId, double[] Matrix)> PoseNodes = new()` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 608 |
| `new` | `GltfAnimation` | `List<GltfAnimationChannel> Channels = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 279 |
| `new` | `GltfAnimation` | `List<GltfAnimationSampler> Samplers = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 280 |
| `new` | `GltfAnimationChannel` | `GltfAnimationTarget Target = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 287 |
| `new` | `GltfDocument` | `GltfAsset Asset = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 98 |
| `new` | `GltfDocument` | `List<GltfScene> Scenes = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 99 |
| `new` | `GltfDocument` | `List<GltfNode> Nodes = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 100 |
| `new` | `GltfDocument` | `List<GltfMesh> Meshes = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 101 |
| `new` | `GltfDocument` | `List<GltfMaterial> Materials = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 102 |
| `new` | `GltfDocument` | `List<GltfTexture> Textures = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 103 |
| `new` | `GltfDocument` | `List<GltfImage> Images = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 104 |
| `new` | `GltfDocument` | `List<GltfSampler> Samplers = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 105 |
| `new` | `GltfDocument` | `List<GltfBuffer> Buffers = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 106 |
| `new` | `GltfDocument` | `List<GltfBufferView> BufferViews = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 107 |
| `new` | `GltfDocument` | `List<GltfAccessor> Accessors = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 108 |
| `new` | `GltfDocument` | `List<GltfSkin> Skins = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 109 |
| `new` | `GltfDocument` | `List<GltfAnimation> Animations = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 110 |
| `new` | `GltfDocument` | `List<GltfCamera> Cameras = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 111 |
| `new` | `GltfDocument` | `List<string> ExtensionsUsed = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 113 |
| `new` | `GltfDocument` | `List<string> ExtensionsRequired = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 114 |
| `new` | `GltfMesh` | `List<GltfPrimitive> Primitives = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 151 |
| `new` | `GltfMorphTarget` | `Dictionary<string, int> Attributes = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 167 |
| `new` | `GltfNode` | `List<int> Children = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 139 |
| `new` | `GltfPrimitive` | `Dictionary<string, int> Attributes = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 157 |
| `new` | `GltfPrimitive` | `List<GltfMorphTarget> Targets = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 161 |
| `new` | `GltfScene` | `List<int> Nodes = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 129 |
| `new` | `GltfSkin` | `List<int> Joints = new()` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 273 |
| `new` | `ImportResult` | `List<string> Messages = new()` | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 51 |
| `new` | `ImportedAudio` | `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 94 |
| `new` | `ImportedAudio` | `List<string> Messages = new()` | `YamaEngine/Assets/Importers/AudioImporter.cs` | 97 |
| `new` | `ImportedTexture` | `List<byte[]> Mipmaps = new()` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 82 |
| `new` | `ImportedTexture` | `List<ImportedTexture> AnimationFrames = new()` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 91 |
| `new` | `ImportedTexture` | `List<string> Messages = new()` | `YamaEngine/Assets/Importers/TextureImporter.cs` | 97 |
| `new` | `InterchangeAnimationClip` | `List<InterchangeBoneTrack> BoneTracks = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 344 |
| `new` | `InterchangeAnimationClip` | `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 347 |
| `new` | `InterchangeBoneTrack` | `List<(float Time, Vector3 Value)> PositionKeys = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 363 |
| `new` | `InterchangeBoneTrack` | `List<(float Time, Quaternion Value)> RotationKeys = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 366 |
| `new` | `InterchangeBoneTrack` | `List<(float Time, Vector3 Value)> ScaleKeys = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 369 |
| `new` | `InterchangeMaterial` | `Dictionary<string, string> ExtraTextureSlots = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 287 |
| `new` | `InterchangeMesh` | `List<Vector3> Vertices = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 154 |
| `new` | `InterchangeMesh` | `List<int> Indices = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 157 |
| `new` | `InterchangeMesh` | `List<Vector3> Normals = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 160 |
| `new` | `InterchangeMesh` | `List<Vector2> UV0 = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 163 |
| `new` | `InterchangeMesh` | `List<Vector4> Tangents = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 166 |
| `new` | `InterchangeMesh` | `List<Vector4> Colors = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 169 |
| `new` | `InterchangeMesh` | `List<InterchangeVertexWeight> BoneWeights = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 172 |
| `new` | `InterchangeMesh` | `List<int> MaterialIndices = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 175 |
| `new` | `InterchangeMesh` | `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 181 |
| `new` | `InterchangeNode` | `List<InterchangeNode> Children = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 120 |
| `new` | `InterchangeNode` | `List<int> MaterialIndices = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 126 |
| `new` | `InterchangeNode` | `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 132 |
| `new` | `InterchangeScene` | `List<InterchangeNode> RootNodes = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 40 |
| `new` | `InterchangeScene` | `List<InterchangeMesh> Meshes = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 43 |
| `new` | `InterchangeScene` | `List<InterchangeMaterial> Materials = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 46 |
| `new` | `InterchangeScene` | `List<InterchangeBone> Bones = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 49 |
| `new` | `InterchangeScene` | `List<InterchangeAnimationClip> AnimationClips = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 52 |
| `new` | `InterchangeScene` | `List<string> ImportMessages = new()` | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 55 |
| `new` | `PlyElement` | `List<PlyProperty> Properties = new()` | `YamaEngine/Assets/Importers/PLYImporter.cs` | 98 |
| `new` | `UsdAdvancedImportOptions` | `Dictionary<string, string> VariantSelections = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 271 |
| `new` | `UsdAttribute` | `List<(double Time, object Value)> TimeSamples = new()` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 354 |
| `new` | `UsdCrateData` | `List<string> Paths = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 83 |
| `new` | `UsdCrateData` | `List<string> Tokens = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 86 |
| `new` | `UsdCrateData` | `List<string> Strings = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 89 |
| `new` | `UsdCrateData` | `List<UsdCrateField> Fields = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 92 |
| `new` | `UsdCrateData` | `List<UsdCrateSpec> Specs = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 95 |
| `new` | `UsdCrateData` | `List<UsdCrateFieldIndex> FieldIndices = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 98 |
| `new` | `UsdCrateSpec` | `List<int> FieldIndices = new()` | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 126 |
| `new` | `UsdPrimNode` | `Dictionary<string, UsdAttribute> Attributes = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 337 |
| `new` | `UsdPrimNode` | `List<UsdPrimNode> Children = new()` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 338 |
| `new` | `UsdPrimNode` | `Dictionary<string, string> VariantSelection = new(StringComparer.Ordinal)` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 339 |
| `new` | `UsdPrimNode` | `List<string> References = new()` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 340 |
| `new` | `UsdPrimNode` | `List<string> Payloads = new()` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 341 |
| `string` | `FbxBinaryTypeCodes` | `const char String  = 'S';  // string (length-prefixed)` | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 89 |
| `yz` | `MeshSimplifier` | `double AB, AC, BC;  // xy, xz, yz` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 89 |
| `z` | `MeshSimplifier` | `double AD, BD, CD;  // x, y, z` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 90 |
| `z²` | `MeshSimplifier` | `double A2, B2, C2;  // x², y², z²` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 88 |
| `加载后的原始数据` | `GltfBuffer` | `byte[]? Data; // 加载后的原始数据` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 243 |
| `变换矩阵` | `FbxImporter` | `double[] Transform; // 变换矩阵 (16 doubles)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 587 |
| `实例化引用路径` | `UsdPrimNode` | `string? InstancePath; // 实例化引用路径` | `YamaEngine/Assets/Importers/UsdImporter.cs` | 342 |
| `常数项` | `MeshSimplifier` | `double D2;          // 常数项` | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 91 |
| `文件总长度` | `GlbHeader` | `uint Length;      // 文件总长度` | `YamaEngine/Assets/Importers/glTFImporter.cs` | 405 |
| `绑定矩阵` | `FbxImporter` | `double[] TransformLink; // 绑定矩阵 (16 doubles)` | `YamaEngine/Assets/Importers/FbxImporter.cs` | 588 |
