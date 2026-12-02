# Contrato KANE3-45 (E4-00) — Contratos de datos y decisiones base

## 1. Estado
Línea base acordada. Sin código funcional.
a
## 2. Archivos
| Ruta | Origen | SHA-256 |
|---|---|---|
| tests/fixtures/real/salida.json | Catálogo C plan IC (salidaC_Ce.json) | 989e43d4a7aa46b57561d740d53f35642db943cf624f558b18258f1f354b5516 (igual al maestro §23.2) |
| tests/fixtures/real/salida_ie.json | Catálogo C plan IE (salidaC_ie.json) | 53bbb051ca27653c78fe79b3cb098393e83a41880be83405f775f3aefcf3b0d2 |
| tests/fixtures/real/evaluacion_ic.json | Salida real Prolog, plan IC (48 combinaciones) | — |
| tests/fixtures/real/evaluacion_ie.json | Salida real Prolog, plan IE (248 combinaciones) | — |
| tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json | Maestro §23.3 (veredictos ficticios) | difiere por formato; contenido igual |

Procedencia de los catálogos: C con los TSV `compu_V3.tsv` / `electro_V3.tsv` e historial aprobado MA0101, FI1101, MA1102, FI1102, FI1201.

## 3. Decisiones confirmadas
- Fuentes: C es autoridad de nombres y horarios; Prolog, de veredicto, razón, selecciones y total (maestro §3).
- Clave de unión: (código de curso, número de grupo), comparación exacta.
- Cuatro criterios de orden (days, gaps, average-start, longest-day); desempate por ordinal; combinaciones vacías al final.
- Equipo de tres: Observer excluido (E4-10).

## 4. Cambio respecto al maestro
La salida de Prolog ya no es solo prevista: el productor real exporta `schemaVersion "1.0"` con
`selecciones`, `creditosTotales`, `cumple` y `razon` (BALANCE_CARRERA / LIMITE_AREA / INCOMPATIBILIDAD),
coincidiendo con el maestro §8. Se versionan dos salidas reales como fixtures. La verificación
estructural completa queda en E4-04 y E4-11.

## 5. Pendientes
- Comandos exactos de C y Racket para el README de integración (E4-11).
- IDE: se usa Visual Studio Community 2026 estable en lugar de Insiders; el SDK lo fija global.json.
