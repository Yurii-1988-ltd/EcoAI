# EcoAI Knowledge — Annex III: Sampling Point Requirements

> **Document type:** Technical implementation documentation  
> **Regulatory source:** Directive (EU) 2024/2881  
> **Current implementation status:** Annex III, Sections A, B, C and D — extraction implemented; persistence model and EF Core schema configuration prepared  
> **Last updated:** 2026-12-26

## Contents

1. [Purpose and scope](#1-purpose-and-scope)
2. [Source document](#2-source-document)
3. [Architecture](#3-architecture)
4. [Quantitative requirements — Section A.1](#4-quantitative-requirements--section-a1)
5. [Qualitative rules — Section A](#5-qualitative-rules--section-a)
6. [API](#6-api)
7. [Dependency injection](#7-dependency-injection)
8. [Verification status](#8-verification-status)
9. [Known limitations](#9-known-limitations)
10. [Next steps](#10-next-steps)
11. [Persistence model and database](#11-persistence-model-and-database)
12. [Known limitations](#12-known-limitations)
13. [Next steps](#13-next-steps)
14. [Change history](#14-change-history)

## 1. Purpose and scope

This functionality extracts requirements governing the number and placement of fixed air-quality sampling points from Annex III of Directive (EU) 2024/2881, including the requirements for ultrafine particle (UFP) monitoring.

The extracted information is intended to support subsequent regulatory analysis in EcoAI, including:

- reviewing the adequacy of air-quality monitoring networks;
- comparing monitoring arrangements with EU requirements;
- identifying potential gaps in the number or placement of sampling points;
- supporting regulatory assessments and analytical reports.

The implementation keeps six extracted data groups separate:

1. **Regulatory standards** — pollutant limit values, averaging periods, units, exceedances and compliance deadlines.
2. **Section A.1 quantitative sampling-point requirements** — numerical minimums, population ranges, pollutant groups and reduction conditions.
3. **Section A qualitative rules** — placement conditions, traffic-emission representation, background/hotspot relationships and point-source assessment principles.
4. **Section B average-exposure sampling-point requirements**.
5. **Section C critical-level sampling-point requirements**.
6. **UFP sampling-point requirements** — requirements extracted from Annex III, Section D and Annex VII, Section 4.

This document describes the implementation completed so far. Planned work is explicitly identified as such.

## 2. Source document

**Regulatory document:** Directive (EU) 2024/2881  
**Document title:** Directive (EU) 2024/2881 of the European Parliament and of the Council on ambient air quality and cleaner air for Europe  
**Stored Knowledge document ID:**

```text
7d6de050-049c-432a-8139-c0ca2680443f
```

The document is stored in the Knowledge module. Extraction operates on the normalized text held in `KnowledgeDocuments.Content`.

The source document is retrieved through `IKnowledgeDocumentRepository`; the parser does not independently download the EUR-Lex document.

## 3. Architecture

The implementation follows the existing EcoAI modular architecture and CQRS approach.

### 3.1 Application layer

The Application layer contains:

**Result models**

- `ExtractedSamplingPointRequirement`
- `ExtractedSamplingPointRule`

**Extractor abstractions**

- `ISamplingPointRequirementExtractor`
- `ISamplingPointRuleExtractor`

**CQRS requests and handlers**

- `ExtractSamplingPointRequirementsQuery`
- `ExtractSamplingPointRequirementsQueryHandler`
- `ExtractSamplingPointRulesQuery`
- `ExtractSamplingPointRulesQueryHandler`

Each handler:

1. retrieves the document using `IKnowledgeDocumentRepository`;
2. returns a not-found error if the document does not exist;
3. returns a validation error if `Content` is empty;
4. invokes the corresponding extractor;
5. returns the extracted collection.

### 3.2 Infrastructure layer

The Infrastructure layer contains the EUR-Lex parsers and extractor implementations.

**Parsers**

- `EurLexSamplingPointsParser`
- `EurLexSamplingPointRulesParser`

**Extractor implementations**

- `SamplingPointRequirementExtractor`
- `SamplingPointRuleExtractor`

The extractors delegate parsing to their respective parser. Cancellation is checked before parsing.

### 3.3 Presentation layer

`KnowledgeImportController` exposes HTTP endpoints that dispatch the CQRS requests through the existing sender/MediatR pipeline.

### 3.4 Data flow

```text
HTTP request
    |
    v
KnowledgeImportController
    |
    v
CQRS Query
    |
    v
Query Handler
    |
    +----> IKnowledgeDocumentRepository
    |          |
    |          v
    |      KnowledgeDocuments.Content
    |
    v
Extractor interface
    |
    v
Infrastructure extractor
    |
    v
EUR-Lex parser
    |
    v
Extracted result collection
    |
    v
JSON response
```

Extraction handlers return extracted collections. Dedicated Domain entities, DbSets and EF Core configurations have now been added for the six data groups; the database migration has been generated and its `ExtractionVersion` column types corrected. The migration's application to the target database has not been confirmed. Repository-based persistence and read APIs are still in progress.

## 4. Quantitative requirements — Section A.1

### 4.1 Model

`ExtractedSamplingPointRequirement` represents tabular, quantitative requirements.

Its fields include:

| Field | Meaning |
|---|---|
| `MeasurementType` | Measurement type |
| `PollutantGroup` | Pollutant or pollutant group |
| `PopulationRange` | Population range represented by the table row |
| `MinimumPopulationThousands` | Lower population boundary, in thousands |
| `MaximumPopulationThousands` | Upper population boundary, in thousands |
| `MinimumSamplingPoints` | Minimum number of sampling points |
| `ReductionPercentage` | Applicable reduction percentage, when specified |
| `AdditionalSamplingPointRule` | Additional rule for calculating sampling points |
| `SourceDocument` | Regulatory source |
| `Annex` | Annex identifier |
| `Section` | Section identifier |
| `Point` | Point identifier |
| `Table` | Table identifier |
| `AdditionalCondition` | Additional condition or clarification |

### 4.2 Tables implemented

The parser extracts the following tables from Annex III, Section A, Point 1:

| Table | Subject | Extracted records |
|---|---|---:|
| Table 1 | Minimum sampling points for fixed measurements | 55 |
| Table 2 | Ozone sampling points | 8 |
| Table 3 | Minimum sampling points where a 50% reduction applies | 55 |
| Table 4 | Ozone sampling points where a 50% reduction applies | 8 |
| **Total** | | **126** |

The five pollutant groups used for the tabular requirements are:

1. `NO2, SO2, CO, benzene`
2. `PM10`
3. `PM2,5`
4. `Pb, Cd, As, Ni in PM10`
5. `Benzo(a)pyrene in PM10`

### 4.3 Validation status

The extracted JSON was reviewed and explicitly confirmed as valid and matching the expected reference for Annex III, Section A, Point 1.

The verified record distribution is:

```text
Table 1: 55
Table 2:  8
Table 3: 55
Table 4:  8
Total:  126
```

The parser accounts for the normalized document's table layout, where population bands and their corresponding values can be split across multiple text lines.

**Important:** the verified A.1 parser is a stable implementation and should not be changed as part of work on other Annex III sections unless a specific defect is identified.

## 5. Qualitative rules — Section A

### 5.1 Model

`ExtractedSamplingPointRule` represents qualitative requirements that cannot be expressed adequately as a simple table row.

Fields:

| Field | Meaning |
|---|---|
| `RuleType` | Rule category |
| `Description` | Textual description of the requirement |
| `PollutantGroup` | Applicable pollutant or pollutant group, if specified |
| `LocationType` | Sampling-point location category, if applicable |
| `SourceDocument` | Regulatory source |
| `Annex` | Annex identifier |
| `Section` | Section identifier |
| `Point` | Point identifier |
| `AdditionalCondition` | Additional condition or clarification |

### 5.2 Rules currently extracted

The parser currently returns six rules from Annex III, Section A.

| Rule type | Point | Description |
|---|---:|---|
| `MinimumLocations` | 1 | Each zone must include a background location and an air-pollution hotspot, provided this does not increase the required number of sampling points. |
| `TrafficEmissions` | 1 | For NO2, particulate matter, benzene and CO, at least one sampling point must focus on the contribution from transport emissions. |
| `SingleSamplingPoint` | 1 | If only one sampling point is required, it must be located at an air-pollution hotspot. |
| `HotspotRatio` | 1 | Urban-background and hotspot sampling-point totals must not differ by more than a factor of two for the specified pollutants. |
| `BackgroundRequirements` | 1 | PM2.5 and NO2 urban-background sampling points must meet the requirements in Annex III, Point B. |
| `PointSourceAssessment` | 2 | Sampling near point sources is determined with regard to emission densities, likely pollution distribution and potential population exposure; siting may also allow BAT monitoring. |

For `PointSourceAssessment`, the extracted additional condition refers to BAT under Directive 2010/75/EU.

### 5.3 Validation status

The qualitative-rules endpoint was called successfully using the stored Directive document. The returned JSON contained all six expected rules, with the expected Annex, Section and Point references.

### 5.4 Parser scope limitation

The current `EurLexSamplingPointRulesParser` checks for identifying phrases in the supplied document text. It does not yet isolate the Annex III, Section A text before searching.

This worked for the current source document and produced the expected six records. However, searching the entire document can create false matches if the same phrases occur elsewhere.

Before expanding extraction to other sections or documents, scope detection should be strengthened so that each parser operates only on its intended Annex/Section/Point content.


## 6. Additional Annex III extraction sections

### 6.1 Section B — average exposure sampling points

The Application result model is `ExtractedAverageExposureSamplingPointRequirement`.

The extracted fields are:

| Field | Meaning |
|---|---|
| `Pollutant` | Pollutant covered by the requirement |
| `RequirementType` | Type of average-exposure sampling-point requirement |
| `MinimumSamplingPoints` | Minimum number of sampling points |
| `PopulationUnit` | Population unit, when specified |
| `ApplicabilityCondition` | Condition governing applicability |
| `CanCoincideWithSectionA` | Whether the point may coincide with a Section A sampling point |
| `SourceDocument` | Regulatory source |
| `Annex` | Annex identifier |
| `Section` | Section identifier |
| `Point` | Point identifier |

The Section B extraction currently returns **4 records**.

### 6.2 Section C — critical-level sampling points

The Application result model is `ExtractedCriticalLevelSamplingPointRequirement`.

The extracted fields are:

| Field | Meaning |
|---|---|
| `RequirementType` | Type of critical-level requirement |
| `PollutantGroup` | Applicable pollutant or pollutant group |
| `AreaPerSamplingPointKm2` | Area represented by a sampling point, in km² |
| `ApplicabilityCondition` | Condition governing applicability |
| `AssessmentCondition` | Assessment condition |
| `SpecialCondition` | Special or additional condition |
| `SourceDocument` | Regulatory source |
| `Annex` | Annex identifier |
| `Section` | Section identifier |
| `Point` | Point identifier |

The Section C extraction currently returns **4 records**.

### 6.3 Section D and Annex VII — ultrafine particles

The Application result model is `ExtractedUltrafineParticleSamplingPointRequirement`.

The extractor combines UFP requirements from Annex III, Section D and monitoring requirements from Annex VII, Section 4.

The extracted fields are:

| Field | Meaning |
|---|---|
| `RequirementType` | Type of UFP requirement |
| `Pollutant` | Pollutant covered by the requirement |
| `MinimumSamplingPoints` | Minimum number of sampling points |
| `PopulationPerSamplingPoint` | Population represented by each sampling point |
| `MinimumPopulationThreshold` | Minimum population threshold |
| `CanCoincideWithParticulateMatterOrNitrogenDioxide` | Whether the point may coincide with a PM or NO2 sampling point |
| `LocationCondition` | Location condition |
| `ExclusionCondition` | Optional exclusion condition |
| `MeasurementCondition` | Measurement condition |
| `SitingCondition` | Sampling-point siting condition |
| `SourceDocument` | Regulatory source |
| `Annex` | Annex identifier |
| `Section` | Section identifier |
| `Point` | Optional point identifier |

The combined UFP extraction currently returns **6 records**.

## 7. API

The following endpoints are implemented in `KnowledgeImportController`.

### 6.1 Extract quantitative sampling-point requirements

```http
POST /api/knowledge/documents/document/{documentId}/extract-sampling-points
```

Example document ID:

```text
7d6de050-049c-432a-8139-c0ca2680443f
```

Returns the extracted `ExtractedSamplingPointRequirement` collection as JSON.

### 6.2 Extract qualitative sampling-point rules

```http
POST /api/knowledge/documents/document/{documentId}/extract-sampling-point-rules
```

Example document ID:

```text
7d6de050-049c-432a-8139-c0ca2680443f
```

Returns the extracted `ExtractedSamplingPointRule` collection as JSON.

Both endpoints invoke the Application layer through the existing CQRS/MediatR pipeline.

## 8. Dependency injection

The Knowledge Infrastructure dependency-injection setup registers the parser and extractor implementations.

The relevant registrations are:

```csharp
// Quantitative sampling point requirements
services.AddScoped<EurLexSamplingPointsParser>();
services.AddScoped<
    ISamplingPointRequirementExtractor,
    SamplingPointRequirementExtractor>();

// Qualitative sampling point rules
services.AddScoped<EurLexSamplingPointRulesParser>();
services.AddScoped<
    ISamplingPointRuleExtractor,
    SamplingPointRuleExtractor>();
```

The extractor implementations depend on their corresponding parser types. Both parser and extractor registrations are required.

A dependency-resolution error occurred when `EurLexSamplingPointRulesParser` was not registered. Adding the parser registration resolved the issue, and the application subsequently ran successfully.

## 9. Verification status

| Item | Status |
|---|---|
| Annex III, Section A.1 quantitative extraction | 126 records; output reviewed and confirmed |
| Annex III, Section A qualitative extraction | 6 rules; output reviewed |
| Annex III, Section B extraction | 4 records returned |
| Annex III, Section C extraction | 4 records returned |
| Annex III, Section D / Annex VII UFP extraction | 6 records returned |
| Six extracted-data Domain entities | Added |
| Six EF Core configurations | Added |
| `KnowledgeDbContext` DbSets | Added |
| `add_entities` migration | Generated; `ExtractionVersion` type mismatch corrected |
| Repository persistence | In progress |

The verification statements reflect the build and runtime results reported during implementation. They do not imply that automated tests have been added or that the database migration has been applied.

## 10. Persistence model and database

### 10.1 Domain entities

Dedicated Domain entities have been created for the six extracted data groups:

- `RegulatoryStandard`
- `SamplingPointRequirement`
- `SamplingPointRule`
- `AverageExposureSamplingPointRequirement`
- `CriticalLevelSamplingPointRequirement`
- `UltrafineParticleSamplingPointRequirement`

Each entity stores the source `DocumentId`, the fields corresponding to its extraction result model, `ExtractedAtUtc` and `ExtractionVersion`.

The extracted-data entities remain separate from the `KnowledgeDocument` aggregate. `DocumentId` is a logical reference; no EF Core foreign-key relationship to `KnowledgeDocument` has been configured.

### 10.2 DbContext and table configuration

`KnowledgeDbContext` exposes the six corresponding DbSets:

- `RegulatoryStandards`
- `SamplingPointRequirements`
- `SamplingPointRules`
- `AverageExposureSamplingPointRequirements`
- `CriticalLevelSamplingPointRequirements`
- `UltrafineParticleSamplingPointRequirements`

The entities are mapped to separate tables in the `knowledge` schema. EF Core configurations define primary keys, required/optional columns, string lengths, decimal precision and indexes. Indexes include `DocumentId` and group-specific composite indexes.

`ExtractionVersion` is consistently represented as `string` with a maximum length of 50 characters across all six entities.

### 10.3 Migration and persistence implementation status

A migration named `add_entities` was generated for the six tables. During review, the `ExtractionVersion` type mismatch in five entity models was corrected from `int` to `string`; the migration was regenerated/adjusted so those columns use `nvarchar(50)`. The UFP entity already used `string`.

The current implementation checkpoint is:

| Item | Status |
|---|---|
| Six Domain entities | Added |
| Six DbSets in `KnowledgeDbContext` | Added |
| Six EF Core entity configurations | Added |
| Six-table migration | Generated; `ExtractionVersion` types corrected |
| Migration applied to database | Not confirmed |
| `IRegulatoryStandardRepository` | Interface added |
| Repository implementation | Not yet implemented |
| Persistence repositories for the other five groups | Not yet implemented |
| Orchestration to replace old extracted rows and save new results | Not yet implemented |
| Read APIs for persisted results | Not yet implemented |

The intended replacement workflow is to delete existing extracted rows for a document and add the newly extracted rows, committing the changes through the existing `IKnowledgeUnitOfWork`. This workflow has not yet been implemented.

## 11. Known limitations

The following work has not yet been implemented:

- implementation of repository persistence for all six extracted-data groups;
- orchestration that saves extraction results and replaces previous rows for a document;
- confirmation that the `add_entities` migration has been applied to the target database;
- API endpoints for retrieving previously persisted extraction results;
- Admin UI for browsing, filtering or comparing these requirements;
- robust isolation of Annex/Section/Point text before parsing;
- automated tests for the new parsers and handlers.

The current extraction endpoints parse the stored document content and return JSON. They do not save the results to the database.

## 13. Next steps

Recommended implementation sequence:

1. **Annex III, Section B** — minimum sampling points for PM2.5 and NO2 average-exposure reduction obligations.
2. **Annex III, Section C** — sampling requirements for critical levels of SO2 and NOx and ozone long-term objectives.
3. **Annex III, Section D** — monitoring requirements for ultrafine particles (UFP).
4. Review extraction coverage and validate results against the Directive.
5. Complete repository interfaces and Infrastructure implementations for all six extracted-data groups.
6. Implement the extraction-result persistence workflow, replacing previous rows for the same document in a controlled unit of work.
7. Apply and verify the `add_entities` migration against the target database.
8. Add read APIs for persisted regulatory data.
9. Implement Admin UI for browsing and analysing extracted requirements.

Quantitative requirements and qualitative rules should remain separate models unless a later domain analysis establishes a clear reason to unify them.

## 14. Change history

| Date | Change |
|---|---|
| 2026-12-25 | Documented the completed Annex III, Section A.1 quantitative extraction (126 records). |
| 2026-12-25 | Documented the completed Annex III, Section A qualitative extraction (6 rules). |
| 2026-12-25 | Documented models, extractors, parsers, CQRS handlers, DI registrations and API endpoints for Section A. |
| 2026-12-26 | Documented extraction for Annex III, Sections B and C, and UFP requirements from Annex III, Section D and Annex VII, Section 4. |
| 2026-12-26 | Documented six extracted-data Domain entities, DbSets, EF Core configurations and the `add_entities` migration. |
| 2026-12-26 | Recorded the repository-persistence checkpoint and revised next steps. |

---

**Current project checkpoint:** Extraction for Annex III, Sections A, B, C and D, together with UFP monitoring requirements from Annex VII, Section 4, is implemented. Six persistence entities, DbSets, EF Core configurations and the `add_entities` migration have been prepared. Repository persistence is the current implementation stage.
