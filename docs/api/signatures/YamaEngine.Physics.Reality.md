# 签名倒排索引 · `YamaEngine.Physics.Reality`

> 287 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 287 |
| 不同成员名 | 237 |
| 涉及类型 | 29 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActivationEnergyJPerMol` | `ChemReaction` | `double ActivationEnergyJPerMol = 50000.0` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 131 |
| `ActivationEnergyJPerMol` | `ReversibleReaction` | `double ActivationEnergyJPerMol = 50000.0` | `YamaEngine/Physics/Reality/RealityGas.cs` | 116 |
| `Active` | `ActiveCellSet` | `IReadOnlyCollection<int> Active` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 62 |
| `ActiveState` | `RealitySnapshot` | `Dictionary<string, string> ActiveState` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 29 |
| `Add` | `SpeciesField` | `void Add(int cell, string species, double moles)` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 46 |
| `AddHeat` | `ThermalGrid` | `void AddHeat(int i, double joules)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 78 |
| `AllFinite` | `WalkReport` | `bool AllFinite = true` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 119 |
| `AmbientK` | `ChemUnits` | `const double AmbientK = 293.15` | `YamaEngine/Physics/Reality/RealityCore.cs` | 113 |
| `AmbientK` | `RealitySnapshot` | `double AmbientK` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 43 |
| `AmbientK` | `ThermalGrid` | `double AmbientK = ChemUnits.AmbientK` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 26 |
| `ApplyTo` | `ThermalExpansion` | `double ApplyTo(MaterialDegradation degradation, ThermalGrid grid, int cell)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 25 |
| `At` | `SpeciesField` | `Dictionary<string, double> At(int i)` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 30 |
| `AtmospherePa` | `ChemUnits` | `const double AtmospherePa = 101325.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 114 |
| `AutoignitionK` | `ChemSubstance` | `double AutoignitionK = 0.0;          // 0 = 不可燃` | `YamaEngine/Physics/Reality/RealityCore.cs` | 24 |
| `BalanceError` | `SpeciesField` | `double BalanceError(IReadOnlyDictionary<string, double> before)` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 106 |
| `BalanceReport` | `ChemEquation` | `string BalanceReport = ""` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 59 |
| `BodySink` | `RealityWorld` | `IRealityBodySink? BodySink` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 83 |
| `BoilingK` | `ChemSubstance` | `double BoilingK = 373.15` | `YamaEngine/Physics/Reality/RealityCore.cs` | 21 |
| `Broken` | `DegradationCell` | `bool Broken` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 121 |
| `BurnRateKgPerS` | `CombustionModel` | `double BurnRateKgPerS = 0.02` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 172 |
| `Burst` | `Cell` | `bool Burst` | `YamaEngine/Physics/Reality/RealityGas.cs` | 41 |
| `BurstCount` | `Cell` | `long BurstCount` | `YamaEngine/Physics/Reality/RealityGas.cs` | 46 |
| `BurstPressurePa` | `Cell` | `double BurstPressurePa = 5.0 * ChemUnits.AtmospherePa` | `YamaEngine/Physics/Reality/RealityGas.cs` | 40 |
| `CO2ProducedMol` | `RealityMassLedger` | `double CO2ProducedMol` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 14 |
| `Capture` | `ActiveCellSet` | `void Capture(IDictionary<string, string> d, string p)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 95 |
| `Catalyst` | `ChemReaction` | `string Catalyst = ""` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 134 |
| `CatalystMultiplier` | `ChemReaction` | `double CatalystMultiplier = 1.0` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 135 |
| `Cell` | `RealityEvent` | `readonly int Cell` | `YamaEngine/Physics/Reality/RealityCore.cs` | 134 |
| `CellSize` | `RealitySnapshot` | `double CellSize` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 33 |
| `CellSize` | `ThermalGrid` | `readonly double CellSize` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 13 |
| `Cells` | `Cell` | `IReadOnlyList<Cell> Cells` | `YamaEngine/Physics/Reality/RealityGas.cs` | 45 |
| `Cells` | `MaterialDegradation` | `IReadOnlyList<DegradationCell> Cells` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 133 |
| `CheckBalance` | `ChemEquation` | `static bool CheckBalance(IReadOnlyList<ChemTerm> reactants,` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 90 |
| `ChemReactor` | `ChemReactor` | `ChemReactor(ChemSubstanceTable table)` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 164 |
| `ChemSubstanceTable` | `ChemSubstanceTable` | `ChemSubstanceTable(bool withDefaults = true)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 42 |
| `ChemTerm` | `ChemTerm` | `ChemTerm(double coefficient, string formula)` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 50 |
| `ClampFlux` | `SpeciesField` | `bool ClampFlux = true` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 14 |
| `Coefficient` | `ChemTerm` | `readonly double Coefficient` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 48 |
| `Combustion` | `RealityWorld` | `readonly CombustionModel Combustion` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 73 |
| `CombustionBurnRate` | `RealitySnapshot` | `double CombustionBurnRate` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 46 |
| `CombustionMinO2` | `RealitySnapshot` | `double CombustionMinO2` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 45 |
| `CombustionSpreadBoost` | `RealitySnapshot` | `double CombustionSpreadBoost` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 47 |
| `Conductivity` | `ThermalGrid` | `readonly double[] Conductivity` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 17 |
| `ConductivityWMK` | `ChemSubstance` | `double ConductivityWMK = 0.6` | `YamaEngine/Physics/Reality/RealityCore.cs` | 19 |
| `Conservation` | `RealityScenarioResult` | `ConservationReport Conservation` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 35 |
| `Conservation` | `RealityWorld` | `ConservationReport Conservation()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 202 |
| `ConservationReport` | `ConservationReport` | `ConservationReport(double e, double m, double el, double f)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 16 |
| `Coords` | `ThermalGrid` | `(int x, int y, int z) Coords(int i)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 45 |
| `Corrosion` | `DegradationCell` | `double Corrosion` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 119 |
| `Corrosion` | `RealitySnapshot` | `double[] Corrosion` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 56 |
| `CorrosionRatePerMol` | `ChemSubstance` | `double CorrosionRatePerMol = 0.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 28 |
| `CorrosionScale` | `MaterialDegradation` | `double CorrosionScale = 1.0` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 129 |
| `CorrosionScale` | `RealitySnapshot` | `double CorrosionScale` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 51 |
| `Count` | `ActiveCellSet` | `int Count` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 61 |
| `Count` | `SpeciesField` | `readonly int Count` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 13 |
| `Count` | `ThermalGrid` | `int Count` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 43 |
| `CountAtoms` | `ChemFormula` | `static Dictionary<string, int> CountAtoms(string formula)` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 12 |
| `Cp` | `ThermalGrid` | `readonly double[] Cp` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 16 |
| `Current` | `RealitySchema` | `const int Current = 2` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 143 |
| `Damage` | `DegradationCell` | `double Damage` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 118 |
| `Damage` | `RealitySnapshot` | `double[] Damage` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 55 |
| `Degradation` | `RealityWorld` | `readonly MaterialDegradation Degradation` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 74 |
| `DensityKgM3` | `ChemSubstance` | `double DensityKgM3 = 1000.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 17 |
| `Detail` | `RealityEvent` | `readonly string Detail` | `YamaEngine/Physics/Reality/RealityCore.cs` | 135 |
| `Deterministic` | `WalkReport` | `bool Deterministic` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 120 |
| `DiffusivityM2S` | `ChemSubstance` | `double DiffusivityM2S = 1e-5` | `YamaEngine/Physics/Reality/RealityCore.cs` | 26 |
| `ElasticModulusMPa` | `ThermalExpansion` | `double ElasticModulusMPa = 200000.0;   // 钢量级` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 13 |
| `ElementBalanceError` | `ChemReactor` | `static double ElementBalanceError(IReadOnlyDictionary<string, double> before,` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 201 |
| `ElementError` | `ConservationReport` | `readonly double ElementError` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 14 |
| `Emissivity` | `RealitySnapshot` | `double Emissivity` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 42 |
| `Emissivity` | `ThermalGrid` | `double Emissivity = 0.85` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 27 |
| `Enabled` | `ActiveCellSet` | `bool Enabled` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 63 |
| `Enabled` | `ChemReaction` | `bool Enabled = true` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 136 |
| `EnergyBalanceError` | `ThermalGrid` | `double EnergyBalanceError(double initialEnergy)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 161 |
| `EnergyError` | `ConservationReport` | `readonly double EnergyError` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 12 |
| `EnergyIn` | `RealitySnapshot` | `double EnergyIn` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 37 |
| `EnergyIn` | `ThermalGrid` | `double EnergyIn` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 24 |
| `EnergyOut` | `RealitySnapshot` | `double EnergyOut` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 38 |
| `EnergyOut` | `ThermalGrid` | `double EnergyOut` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 25 |
| `EnthalpyKJPerMol` | `ChemReaction` | `double EnthalpyKJPerMol = 0.0;      // 负 = 放热` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 133 |
| `EnthalpyKJPerMol` | `ReversibleReaction` | `double EnthalpyKJPerMol = 0.0` | `YamaEngine/Physics/Reality/RealityGas.cs` | 120 |
| `EquilibriumK` | `ReversibleReaction` | `double EquilibriumK(double kelvin)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 124 |
| `EventCell` | `RealitySnapshot` | `int[] EventCell` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 62 |
| `EventCount` | `RealityScenarioResult` | `int EventCount` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 39 |
| `EventDetail` | `RealitySnapshot` | `string[] EventDetail` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 64 |
| `EventKind` | `RealitySnapshot` | `string[] EventKind` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 63 |
| `EventTime` | `RealitySnapshot` | `double[] EventTime` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 60 |
| `EventValue` | `RealitySnapshot` | `double[] EventValue` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 61 |
| `ExtinctionCount` | `CombustionModel` | `long ExtinctionCount` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 176 |
| `FatigueRate` | `RealitySnapshot` | `double FatigueRate` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 49 |
| `FatigueRatePerS` | `MaterialDegradation` | `double FatigueRatePerS = 0.01` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 127 |
| `FixedStep` | `RealityWorld` | `double FixedStep` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 87 |
| `Formula` | `ChemSubstance` | `string Formula = ""` | `YamaEngine/Physics/Reality/RealityCore.cs` | 15 |
| `Formula` | `ChemTerm` | `readonly string Formula` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 49 |
| `ForwardPreExponential` | `ReversibleReaction` | `double ForwardPreExponential = 1.0` | `YamaEngine/Physics/Reality/RealityGas.cs` | 115 |
| `ForwardSteps` | `ReversibleReaction` | `long ForwardSteps` | `YamaEngine/Physics/Reality/RealityGas.cs` | 121 |
| `FractureCount` | `MaterialDegradation` | `long FractureCount` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 130 |
| `Fractures` | `RealityScenarioResult` | `int Fractures` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 41 |
| `Fuel` | `RealitySnapshot` | `double[] Fuel` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 53 |
| `FuelConsumedKg` | `RealityMassLedger` | `double FuelConsumedKg` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 12 |
| `FuelEpsilonKg` | `ActiveCellSet` | `double FuelEpsilonKg` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 59 |
| `FuelKg` | `ThermalGrid` | `readonly double[] FuelKg` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 18 |
| `FuelRemainingKg` | `RealityScenarioResult` | `double FuelRemainingKg` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 37 |
| `GasConstant` | `ChemUnits` | `const double GasConstant = 8.314462618;       // J/(mol·K)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 110 |
| `Get` | `ChemSubstanceTable` | `ChemSubstance Get(string name)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 47 |
| `Grid` | `RealityWorld` | `readonly ThermalGrid Grid` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 70 |
| `H2OProducedMol` | `RealityMassLedger` | `double H2OProducedMol` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 15 |
| `HeatOfCombustionMJKg` | `ChemSubstance` | `double HeatOfCombustionMJKg = 0.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 25 |
| `HydrogenCatalyticSynthesis` | `RealityScenarioLibrary` | `static RealityScenarioResult HydrogenCatalyticSynthesis()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 64 |
| `IgnitionCount` | `CombustionModel` | `long IgnitionCount` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 175 |
| `Ignitions` | `RealityScenarioResult` | `int Ignitions` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 40 |
| `ImpulseScale` | `Cell` | `double ImpulseScale` | `YamaEngine/Physics/Reality/RealityGas.cs` | 48 |
| `Index` | `ThermalGrid` | `int Index(int x, int y, int z)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 44 |
| `InitialEnergy` | `RealityWorld` | `double InitialEnergy` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 88 |
| `Initialize` | `ActiveCellSet` | `void Initialize(ThermalGrid grid)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 65 |
| `Integrity` | `DegradationCell` | `double Integrity = 1.0` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 120 |
| `Integrity` | `RealitySnapshot` | `double[] Integrity` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 57 |
| `IsBalanced` | `ChemEquation` | `bool IsBalanced` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 58 |
| `IsFuel` | `ChemSubstance` | `bool IsFuel` | `YamaEngine/Physics/Reality/RealityCore.cs` | 29 |
| `IsSupported` | `RealitySchema` | `static bool IsSupported(int version)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 145 |
| `Items` | `ChemSubstanceTable` | `IReadOnlyDictionary<string, ChemSubstance> Items` | `YamaEngine/Physics/Reality/RealityCore.cs` | 40 |
| `J` | `ThermalGrid` | `readonly double[] LatentCapacity; // 该格相变总需求（J）` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 20 |
| `K` | `ThermalGrid` | `readonly double[] T;               // K` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 14 |
| `KelvinZeroC` | `ChemUnits` | `const double KelvinZeroC = 273.15` | `YamaEngine/Physics/Reality/RealityCore.cs` | 112 |
| `LastElementError` | `RealityWorld` | `double LastElementError` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 92 |
| `LastEnergyError` | `RealityWorld` | `double LastEnergyError` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 90 |
| `LastMassError` | `RealityWorld` | `double LastMassError` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 91 |
| `LastMaxFluxRatio` | `RealityWorld` | `double LastMaxFluxRatio` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 93 |
| `LastSubsteps` | `ThermalGrid` | `int LastSubsteps` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 29 |
| `Latent` | `RealitySnapshot` | `double[] Latent` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 54 |
| `LatentFusionKJKg` | `ChemSubstance` | `double LatentFusionKJKg = 334.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 22 |
| `LatentVaporKJKg` | `ChemSubstance` | `double LatentVaporKJKg = 2260.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 23 |
| `LegacyUnversioned` | `RealitySchema` | `const int LegacyUnversioned = 1` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 144 |
| `LimitingExtent` | `ChemEquation` | `static double LimitingExtent(IReadOnlyList<ChemTerm> reactants,` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 114 |
| `LinearExpansionPerK` | `ThermalExpansion` | `double LinearExpansionPerK = 12e-6` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 14 |
| `MassError` | `ConservationReport` | `readonly double MassError` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 13 |
| `MassKg` | `ThermalGrid` | `readonly double[] MassKg` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 15 |
| `MaterialDegradation` | `MaterialDegradation` | `MaterialDegradation(int cellCount)` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 135 |
| `MaxCflFraction` | `RealitySnapshot` | `double MaxCflFraction` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 44 |
| `MaxCflFraction` | `ThermalGrid` | `double MaxCflFraction = 0.20` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 28 |
| `MaxFluxRatio` | `ConservationReport` | `readonly double MaxFluxRatio` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 15 |
| `MaxObservedPressurePa` | `Cell` | `double MaxObservedPressurePa` | `YamaEngine/Physics/Reality/RealityGas.cs` | 47 |
| `MaxStressMPa` | `ThermalExpansion` | `double MaxStressMPa = 1e6` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 15 |
| `MaxTemperatureK` | `RealityScenarioResult` | `double MaxTemperatureK` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 36 |
| `MeltingK` | `ChemSubstance` | `double MeltingK = 273.15` | `YamaEngine/Physics/Reality/RealityCore.cs` | 20 |
| `MinO2Fraction` | `CombustionModel` | `double MinO2Fraction = 0.10` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 171 |
| `MinerExponent` | `MaterialDegradation` | `double MinerExponent = 2.0` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 126 |
| `MinerExponent` | `RealitySnapshot` | `double MinerExponent` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 48 |
| `MolarMassGPerMol` | `ChemSubstance` | `double MolarMassGPerMol = 18.0;      // g/mol` | `YamaEngine/Physics/Reality/RealityCore.cs` | 16 |
| `Moles` | `IdealGas` | `static double Moles(double pressurePa, double kelvin, double volumeM3)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 20 |
| `Multiply` | `ChemFormula` | `static Dictionary<string, double> Multiply(Dictionary<string, int> atoms, double coefficient)` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 29 |
| `Name` | `ChemSubstance` | `string Name = ""` | `YamaEngine/Physics/Reality/RealityCore.cs` | 14 |
| `Name` | `RealityScenarioResult` | `string Name = ""` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 34 |
| `Near` | `RealityAssert` | `static bool Near(double a, double b, double relTol = 1e-6, double absTol = 1e-9)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 120 |
| `NetGasMoles` | `RealityMassLedger` | `double NetGasMoles` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 18 |
| `Next` | `RealityRng` | `double Next()` | `YamaEngine/Physics/Reality/RealityCore.cs` | 149 |
| `Notes` | `RealityScenarioResult` | `string Notes = ""` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 42 |
| `Nx` | `RealitySnapshot` | `int Nx` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 30 |
| `Ny` | `RealitySnapshot` | `int Ny` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 31 |
| `Nz` | `RealitySnapshot` | `int Nz` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 32 |
| `Nz` | `ThermalGrid` | `readonly int Nx, Ny, Nz` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 12 |
| `O2ConsumedMol` | `RealityMassLedger` | `double O2ConsumedMol` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 13 |
| `OxygenPerKgFuel` | `CombustionModel` | `double OxygenPerKgFuel = 3.0;       // kg O2 / kg fuel（工程近似）` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 173 |
| `Parse` | `ChemEquation` | `static ChemEquation Parse(string text)` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 61 |
| `Parse` | `ChemReaction` | `ChemEquation Equation = ChemEquation.Parse("H2 -> H2")` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 130 |
| `Parse` | `ReversibleReaction` | `ChemEquation Equation = ChemEquation.Parse("H2 -> H2")` | `YamaEngine/Physics/Reality/RealityGas.cs` | 114 |
| `PhaseAt` | `ChemSubstance` | `ChemPhase PhaseAt(double kelvin)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 31 |
| `PreExponential` | `ChemReaction` | `double PreExponential = 1.0` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 132 |
| `PressureAt` | `Cell` | `double PressureAt(int cell, SpeciesField species, double kelvin, double cellVolumeM3)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 60 |
| `PressurePa` | `IdealGas` | `static double PressurePa(double moles, double kelvin, double volumeM3)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 17 |
| `PressureRatio` | `IdealGas` | `static double PressureRatio(double t0K, double t1K)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 27 |
| `PressureVessel` | `Cell` | `PressureVessel(int cellCount)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 50 |
| `Products` | `ChemEquation` | `IReadOnlyList<ChemTerm> Products = Array.Empty<ChemTerm>()` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 57 |
| `Range` | `RealityRng` | `double Range(double a, double b)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 154 |
| `Rate` | `ChemReaction` | `double Rate(double kelvin, IReadOnlyDictionary<string, double> moles,` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 139 |
| `Reactants` | `ChemEquation` | `IReadOnlyList<ChemTerm> Reactants = Array.Empty<ChemTerm>()` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 56 |
| `ReactionExtentMol` | `RealityMassLedger` | `double ReactionExtentMol` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 17 |
| `Reactions` | `ChemReactor` | `IReadOnlyList<ChemReaction> Reactions` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 159 |
| `Reactor` | `RealityWorld` | `readonly ChemReactor Reactor` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 72 |
| `RealityEvent` | `RealityEvent` | `RealityEvent(double time, string kind, int cell, string detail, double value)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 137 |
| `RealityRng` | `RealityRng` | `RealityRng(ulong seed)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 146 |
| `RealityWorld` | `RealityWorld` | `RealityWorld(int nx = 8, int ny = 4, int nz = 8, double cellSize = 0.25,` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 98 |
| `RecordCombustion` | `RealityMassLedger` | `void RecordCombustion(double dm, double o2Used, double co2, double h2o, double smoke)` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 21 |
| `ReferenceK` | `ReversibleReaction` | `double ReferenceK = 1.0;                    // T0 下的平衡常数` | `YamaEngine/Physics/Reality/RealityGas.cs` | 118 |
| `ReferenceTemperatureK` | `ReversibleReaction` | `double ReferenceTemperatureK = 298.15` | `YamaEngine/Physics/Reality/RealityGas.cs` | 119 |
| `Refresh` | `ActiveCellSet` | `int Refresh(ThermalGrid grid, IReadOnlyList<RealityEvent> recentEvents)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 74 |
| `RefreshMaterial` | `ThermalGrid` | `void RefreshMaterial(int i)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 62 |
| `Register` | `ChemReactor` | `bool Register(ChemReaction r)` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 166 |
| `Register` | `ChemSubstanceTable` | `void Register(ChemSubstance s)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 46 |
| `RejectedUnbalanced` | `ChemReactor` | `long RejectedUnbalanced` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 162 |
| `RelativeError` | `RealityAssert` | `static double RelativeError(double expected, double actual)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 126 |
| `ResetEnergyBaseline` | `RealityWorld` | `void ResetEnergyBaseline()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 206 |
| `Restore` | `ActiveCellSet` | `void Restore(IReadOnlyDictionary<string, string> d, string p)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 110 |
| `Restore` | `RealityWorld` | `void Restore(string json)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 249 |
| `ReverseSteps` | `ReversibleReaction` | `long ReverseSteps` | `YamaEngine/Physics/Reality/RealityGas.cs` | 122 |
| `Rng` | `RealitySnapshot` | `ulong Rng` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 36 |
| `Rng` | `RealityWorld` | `readonly RealityRng Rng` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 75 |
| `Run` | `WalkReport` | `static WalkReport Run(ulong seed, int steps)` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 125 |
| `RunAll` | `RealityScenarioLibrary` | `static IReadOnlyList<RealityScenarioResult> RunAll()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 93 |
| `SameBalance` | `ChemFormula` | `static bool SameBalance(IReadOnlyDictionary<string, double> a,` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 32 |
| `Schema` | `RealitySnapshot` | `int Schema` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 25 |
| `Sealed` | `Cell` | `bool Sealed` | `YamaEngine/Physics/Reality/RealityGas.cs` | 39 |
| `SensibleEnergy` | `ThermalGrid` | `double SensibleEnergy(int i)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 71 |
| `SetCell` | `ThermalGrid` | `void SetCell(int i, string substanceName, double kelvin)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 48 |
| `SetSealed` | `Cell` | `void SetSealed(int cell, bool sealedCell = true, double burstPa = 5.0 * ChemUnits.AtmospherePa)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 53 |
| `SetState` | `RealityRng` | `void SetState(ulong s)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 148 |
| `SetStress` | `MaterialDegradation` | `void SetStress(int cell, double mpa)` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 138 |
| `ShouldCompute` | `ActiveCellSet` | `bool ShouldCompute(int cell)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 93 |
| `SmokeProducedMol` | `RealityMassLedger` | `double SmokeProducedMol` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 16 |
| `Snapshot` | `RealityWorld` | `string Snapshot()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 209 |
| `SnapshotTotals` | `SpeciesField` | `Dictionary<string, double> SnapshotTotals()` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 43 |
| `Species` | `RealitySnapshot` | `Dictionary<string, double[]> Species` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 65 |
| `Species` | `RealityWorld` | `readonly SpeciesField Species` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 71 |
| `SpeciesField` | `SpeciesField` | `SpeciesField(int cellCount, IEnumerable<string> speciesNames,` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 17 |
| `SpecificHeatJKgK` | `ChemSubstance` | `double SpecificHeatJKgK = 4186.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 18 |
| `SpreadBoostK` | `CombustionModel` | `double SpreadBoostK = 60.0` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 174 |
| `StandardAirMolesPerM3` | `IdealGas` | `static double StandardAirMolesPerM3` | `YamaEngine/Physics/Reality/RealityGas.cs` | 31 |
| `StandardMolarVolumeM3` | `ChemUnits` | `const double StandardMolarVolumeM3 = 0.024465; // m³/mol @ 25°C 1atm` | `YamaEngine/Physics/Reality/RealityCore.cs` | 115 |
| `State` | `RealityRng` | `ulong State` | `YamaEngine/Physics/Reality/RealityCore.cs` | 147 |
| `SteelThermalFracture` | `RealityScenarioLibrary` | `static RealityScenarioResult SteelThermalFracture()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 81 |
| `StefanBoltzmann` | `ChemUnits` | `const double StefanBoltzmann = 5.670374419e-8; // W/(m²·K⁴)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 111 |
| `Step` | `Cell` | `int Step(ThermalGrid grid, SpeciesField species,` | `YamaEngine/Physics/Reality/RealityGas.cs` | 67 |
| `Step` | `ChemReactor` | `double Step(double kelvin, double dt, Dictionary<string, double> moles,` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 173 |
| `Step` | `CombustionModel` | `double Step(ThermalGrid grid, Func<int, Dictionary<string, double>> molesAt,` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 179 |
| `Step` | `MaterialDegradation` | `void Step(ThermalGrid grid, SpeciesField species, double dt,` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 140 |
| `Step` | `RealitySnapshot` | `long Step` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 35 |
| `Step` | `RealityWorld` | `void Step(double dt)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 142 |
| `Step` | `ReversibleReaction` | `double Step(double kelvin, double dt, Dictionary<string, double> moles,` | `YamaEngine/Physics/Reality/RealityGas.cs` | 143 |
| `Step` | `SpeciesField` | `double Step(double dt, double cellSize, Vector3 wind,` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 53 |
| `Step` | `ThermalGrid` | `void Step(double dt, List<RealityEvent> events, double time)` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 106 |
| `StepIndex` | `RealityWorld` | `long StepIndex` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 86 |
| `StepOnce` | `RealityWorld` | `void StepOnce(double dt)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 149 |
| `Steps` | `WalkReport` | `int Steps` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 117 |
| `Stress` | `RealitySnapshot` | `double[] Stress` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 58 |
| `StressMPa` | `DegradationCell` | `double StressMPa` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 117 |
| `StressMPa` | `ThermalExpansion` | `double StressMPa(double deltaK, ChemSubstance? substance = null)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 17 |
| `Substance` | `RealitySnapshot` | `string[] Substance` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 59 |
| `Substance` | `ThermalGrid` | `readonly string[] Substance` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 21 |
| `T` | `RealitySnapshot` | `double[] T` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 52 |
| `Table` | `ChemReactor` | `readonly ChemSubstanceTable Table` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 160 |
| `Table` | `ThermalGrid` | `readonly ChemSubstanceTable Table` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 22 |
| `TemperatureEpsilonK` | `ActiveCellSet` | `double TemperatureEpsilonK` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 58 |
| `Text` | `ChemEquation` | `string Text = ""` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 55 |
| `ThermalGrid` | `ThermalGrid` | `ThermalGrid(int nx, int ny, int nz, double cellSize, ChemSubstanceTable table,` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 31 |
| `ThermalSofteningK` | `MaterialDegradation` | `double ThermalSofteningK = 2000.0` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 128 |
| `ThermalSofteningK` | `RealitySnapshot` | `double ThermalSofteningK` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 50 |
| `Time` | `RealityEvent` | `readonly double Time` | `YamaEngine/Physics/Reality/RealityCore.cs` | 132 |
| `Time` | `RealitySnapshot` | `double Time` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 34 |
| `TimeSeconds` | `RealityWorld` | `double TimeSeconds` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 85 |
| `ToString` | `ConservationReport` | `override string ToString()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 19 |
| `ToString` | `RealityEvent` | `override string ToString()` | `YamaEngine/Physics/Reality/RealityCore.cs` | 139 |
| `ToString` | `RealityMassLedger` | `override string ToString()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 26 |
| `ToString` | `RealityScenarioResult` | `override string ToString()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 43 |
| `ToString` | `WalkReport` | `override string ToString()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 121 |
| `Total` | `SpeciesField` | `double Total(string species)` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 31 |
| `TotalActivations` | `ActiveCellSet` | `long TotalActivations` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 60 |
| `TotalAll` | `SpeciesField` | `double TotalAll()` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 37 |
| `TotalEnergy` | `ThermalGrid` | `double TotalEnergy()` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 72 |
| `TotalReactionSteps` | `ChemReactor` | `long TotalReactionSteps` | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 161 |
| `TryGet` | `ChemSubstanceTable` | `bool TryGet(string name, out ChemSubstance s)` | `YamaEngine/Physics/Reality/RealityCore.cs` | 48 |
| `Validate` | `RealitySchema` | `static void Validate(int version)` | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 146 |
| `Value` | `RealityEvent` | `readonly double Value` | `YamaEngine/Physics/Reality/RealityCore.cs` | 136 |
| `VerifyDeterminism` | `RealityWorld` | `static bool VerifyDeterminism(string snapshot, double dt, int steps)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 308 |
| `VerifyDeterminism` | `RealityWorld` | `static bool VerifyDeterminism(string snapshot, double dt, int steps,` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 312 |
| `VesselBurst` | `RealitySnapshot` | `bool[] VesselBurst` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 27 |
| `VesselBurstPa` | `RealitySnapshot` | `double[] VesselBurstPa` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 28 |
| `VesselSealed` | `RealitySnapshot` | `bool[] VesselSealed` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 26 |
| `Vessels` | `RealityWorld` | `readonly PressureVessel Vessels` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 76 |
| `VolumeM3` | `IdealGas` | `static double VolumeM3(double moles, double kelvin, double pressurePa)` | `YamaEngine/Physics/Reality/RealityGas.cs` | 23 |
| `WaterProducedMol` | `RealityScenarioResult` | `double WaterProducedMol` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 38 |
| `Wind` | `RealityWorld` | `Vector3 Wind` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 84 |
| `WindX` | `RealitySnapshot` | `double WindX` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 39 |
| `WindY` | `RealitySnapshot` | `double WindY` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 40 |
| `WindZ` | `RealitySnapshot` | `double WindZ` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 41 |
| `Within` | `ConservationReport` | `bool Within(double tol)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 18 |
| `WoodFireSpread` | `RealityScenarioLibrary` | `static RealityScenarioResult WoodFireSpread()` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 50 |
| `WorstError` | `WalkReport` | `double WorstError` | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 118 |
| `YieldStrengthMPa` | `ChemSubstance` | `double YieldStrengthMPa = 0.0` | `YamaEngine/Physics/Reality/RealityCore.cs` | 27 |
| `d` | `ReversibleReaction` | `double StandardEnthalpyKJPerMol = -50.0;   // van 't Hoff d(lnK)/dT` | `YamaEngine/Physics/Reality/RealityGas.cs` | 117 |
| `new` | `RealityWorld` | `readonly ActiveCellSet Active = new()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 77 |
| `new` | `RealityWorld` | `readonly ThermalExpansion Expansion = new()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 78 |
| `new` | `RealityWorld` | `readonly List<ReversibleReaction> Equilibria = new()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 79 |
| `new` | `RealityWorld` | `readonly List<RealityEvent> Events = new()` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 80 |
| `new` | `RealityWorld` | `readonly HashSet<string> Catalysts = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Physics/Reality/RealityWorld.cs` | 81 |
| `reaction` | `RealityEvent` | `readonly string Kind;     // ignition / extinction / phase_change / fracture / reaction` | `YamaEngine/Physics/Reality/RealityCore.cs` | 133 |
| `计入总能量` | `ThermalGrid` | `readonly double[] LatentEnergy;   // 已吸收的潜热（J），计入总能量` | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 19 |
| `非质量损失` | `SpeciesField` | `double LastExchange;   // 本步面通量绝对值之和（监控用，非质量损失）` | `YamaEngine/Physics/Reality/RealityTransport.cs` | 15 |
