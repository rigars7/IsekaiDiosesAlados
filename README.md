# ISEKAI DIOSES ALADOS

**Versión: 1.5** (`About.xml` = 1.5, DLL `AssemblyVersion` = 1.5.0.0).

**10 jefes finales alados de poder creciente para RimWorld 1.7**, construidos sobre Isekai RPG Leveling, Isekai Creatures, Isekai Dungeons y Mana Odyssey. Compatible con RimWorld Multiplayer.

![Dios alado (arte base del Arcángel de Isekai Creatures)](docs/images/god_archangel.png)

> Las ilustraciones de este repositorio son las texturas que el mod reutiliza de Isekai Creatures, Isekai Dungeons y Mana Odyssey. Repositorio privado, uso personal.

---

## Historial de versiones

- **1.5** – Corregidos los errores de carga del Serafín Colosal: `collisionRole` válido (`CoreHull` en vez de `CoreSolid`), `lifeStageAges` y `gestationPeriodDays` en la raza, y vulnerabilidad a congelación en el `BodyDef`.
- **1.4** – Primer jefe creado con **Giant Creature Framework**: **Serafín Colosal** (`IG_Colossus`), con esqueleto de 4 nodos, animaciones, barra de jefe GCF y ataques de ala. Se puede generar desde el spawner de desarrollo (`showInDebugSpawner=true`); `combatPower=16000` lo hace elegible como world boss de Isekai.
- **1.3** – **Giant Creature Framework** añadido como dependencia obligatoria. A partir de esta versión, los jefes nuevos se crearán con GCF (rigs multiparte, fases, barras de vida de jefe, partes y armas); los 10 dioses actuales siguen usando la base de Isekai hasta su migración.
- **1.2** – La siguiente misión se entrega **inmediatamente** al matar al dios (antes esperaba 7 días). Si una oferta falla o expira sin kill, se reoferta el mismo dios a los 7 días.
- **1.1** – Botín en tres capas (reliquias + `IsekaiQuestNarrative.GenerateLoot` + cofres), registro del arma legendaria en `IsekaiWeaponDrops.Table`, `Hediff` de Ascensión con `statFactors` de Mana Odyssey e idioma en `Languages/`.

## Concepto

Una cadena de diez encounters. Cada dios es más grande, más resistente y lanza magia de mayor nivel que el anterior. Todos tienen **ataque de área de gran radio** y armadura Alta: pensados para ser un desafío de final de juego, no carne de cañón.

- **Razas**: derivadas de `IsekaiArchangel_RaceBase`, por lo que heredan `RaceMagic` de Mana Odyssey (afinidad Light) y son magos incluso sin serlo.
- **Rangos**: registrados en código como **SSS** (dioses 1-7) y **Nation** (dioses 8-10) mediante `AuthoredCreatureRanks.Register`.
- **Ataques**: espada celestial + lanza de luz, y un `CompProperties_AoeStrike` con radio `7 + nivel` y daño `60 + 22 × nivel`.
- **Evento**: quest de cacería de sitio en el mapa mundial, creada por el worker propio de Isekai. La primera está disponible desde el día 1, **sin vencimiento** hasta que la aceptes. **Al matar a un dios, la siguiente misión aparece de inmediato** (en el siguiente tick), con 14 días para aceptarla. Si una oferta termina sin que el dios muera (vence, se pierde el sitio o caen tus colonos), **se vuelve a ofrecer el mismo dios** a los 7 días: la cadena solo avanza con una muerte.

## Ascensión: la dificultad sube con cada dios caído

Cada dios nace con el hediff `IsekaiGod_Ascension`, con severidad `1 + dioses ya muertos`. Sus etapas (`Defs/Hediffs/GodAscension.xml`) multiplican los stats propios de Mana Odyssey, que su sistema de magia lee por la vía normal de RimWorld:

| Dioses muertos | Potencia | Daño mágico | Reserva / regen. de maná | Vel. de lanzamiento | Enfriamiento | Coste de maná | Poder de invocación |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 0 (dios 1) | ×1,00 | ×1,00 | ×1,00 | ×1,00 | ×1,00 | ×1,00 | ×1,00 |
| 3 (dios 4) | ×1,30 | ×1,36 | ×1,60 | ×1,15 | ×0,88 | ×0,91 | ×1,30 |
| 6 (dios 7) | ×1,60 | ×1,72 | ×2,20 | ×1,30 | ×0,76 | ×0,82 | ×1,60 |
| 9 (dios 10) | ×1,90 | ×2,08 | ×2,80 | ×1,45 | ×0,64 | ×0,73 | ×1,90 |

Esto se suma a la progresión fija de cada raza (vida, armadura, daño AoE). Los números son editables en el XML sin recompilar. El hediff se aplica cuando el dios entra por primera vez a un mapa (`Source/Ascension.cs`) y se ve en su pestaña de salud.

## Mods obligatorios

Para que funcione correctamente **deben estar activos**:

1. **Harmony** (`brrainz.harmony`)
2. **Isekai RPG Leveling** (`JellyCreative.IsekaiLeveling`) – base de rangos, quests y hechizos.
3. **ISEKAI CREATURES ADD-ON** (`Poupun.IsekaiCreaturesAddon`) – raza base del Arcángel y tabla de rangos.
4. **ISEKAI DUNGEONS ADD-ON** (`Poupun.IsekaiDungeonsAddon`) – cofres y sistema de reel.
5. **MANA ODYSSEY** (`JellyCreative.AManaOdyssey`) – magia, hechizos y anillos artefacto.
6. **Giant Creature Framework** (`sanguo.giantcreatureframework`) – base para crear jefes colosales multiparte a partir de ahora.

Opcional pero recomendado: **RimWorld Multiplayer** (`rimworld.multiplayer`). Sin él el mod funciona en singleplayer; con él, la cadena corre solo en el host.

El orden de carga debe ser el indicado en `About/About.xml` (este mod va después de todos los anteriores).

## Instalación

1. Copia la carpeta `IsekaiDiosesAlados` a `...\RimWorld\Mods\`.
2. Actívala en el cargador de mods **en el host y en todos los invitados**, después de:
   - Harmony
   - Isekai RPG Leveling
   - Isekai Creatures
   - Isekai Dungeons
   - MANA ODYSSEY
   - RimWorld Multiplayer
3. Al iniciar partida nueva, la primera quest aparece en la pestaña *Quests*. En una partida ya empezada, aparece al cargar.

Log esperado:

```
[Isekai Dioses Alados] 10 dioses registrados; cadena de quests instalada.
```

## Multiplayer

La **creación de quests y la entrega del botín** se ejecutan **solo en el host** (`Multiplayer.IsHost`). El **registro de muertes** (que alimenta la Ascensión) es estado simple que corre igual en todos los peers, para que la dificultad sea idéntica para todos. Los sitios, pawns y objetos se crean con `PawnGenerator.GeneratePawn`, `GenSpawn.Spawn` y el flujo de quests vanilla, que RimWorld Multiplayer ya sincroniza. No hay estados propios que sincronizar a mano.

Además, `Source/SpawnGuard.cs` añade una segunda pasada en `Map.FinalizeInit`: llama al hook de Isekai y, si por cualquier motivo el jefe no está en el mapa del sitio, lo genera directamente allí. Esto evita que una quest se complete con el sitio vacío.

La cadena avanza con la muerte del jefe (cotejando `Pawn.kindDef`, no `Pawn.def`, que es la raza). Si una quest termina por vencimiento o fallo sin que se registrara la muerte, `GodChainComponent` la cierra y vuelve a ofrecer **el mismo dios** 7 días después, para que nadie se salte un jefe.

---

## Los diez dioses

| # | Nombre | Rango | Poder de combate | Salud (baseHealthScale) | Daño AoE / radio |
|---:|---|---|---:|---:|---:|
| 1 | Ángel Caído | SSS | 3700 | 13 | 82 / 8 |
| 2 | Serafín | SSS | 4600 | 17 | 104 / 9 |
| 3 | Querubín | SSS | 5500 | 21 | 126 / 10 |
| 4 | Arcángel | SSS | 6400 | 25 | 148 / 11 |
| 5 | Dominio | SSS | 7300 | 29 | 170 / 12 |
| 6 | Virtud | SSS | 8200 | 33 | 192 / 13 |
| 7 | Potestad | SSS | 9100 | 37 | 214 / 14 |
| 8 | Principado | SSS | 10000 | 41 | 236 / 15 |
| 9 | Trono | Nation | 10900 | 45 | 258 / 16 |
| 10 | **Dios Supremo** | Nation | 11800 | 49 | 280 / 17 |

El dios final es el único que suelta **dos** cofres de jade y las reliquias de mayor calidad de toda la cadena.

### Magia, alcance y resistencia

- **Vida**: `baseHealthScale` de **149,5** (dios 1) a **1225** (dios 10): diez veces el valor original, creciendo con el eslabón de la cadena.
- **Hechizos adicionales** (todos los dioses, vía `CompManaCore`): **Prismatic Cage**, **Sunburst**, **Sword of Heaven**, **Advent** y **Mana Domain: Elysium**, además de los de su afinidad Light.
- **Alcance**: `SpellContext.Range` se multiplica por `1 + 0,25 × nivel` y recibe `+3 × nivel` celdas, con un tope de **80 celdas** (`Patch_GodSpellRange`), para que peleen a distancia sin cubrir todo el mapa.
- **Jefes de mundo**: `isBoss=true` en los 10 `PawnKindDef`, `combatPower` de 3700 a 11800 (elegibles para el sistema de world boss de Isekai) y spawn en sitios del mapa mundial.

---

## Drop table

El botín se genera **al morir el dios** en el lugar donde cayó (la posición se captura en un prefijo de `Pawn.Kill`, porque después de morir el pawn ya no tiene mapa), desde código del host con `GenPlace.TryPlaceThing` (camino vanilla sincronizado por MP). Se dejó de usar `fixedInventory` porque un inventario grande puede hacer fallar `PawnGenerator` y dejar el sitio de la quest vacío. Además, el cofre utiliza el sistema de reel de Isekai Dungeons y puede contener **cualquier arma/armadura forjable** de la partida, con sesgo por grado técnico del cofre.

### Botín de Isekai Creatures

Además de las reliquias propias, cada dios suelta:

- **Un lote de la tabla de botín de Isekai Creatures** (`IsekaiQuestNarrative.GenerateLoot`): núcleos de maná, núcleos de refuerzo, fragmentos de estrella, componentes espaciales, plasteel, oro y medicina ultratech. El rango del lote crece con la cadena: **S** (dioses 1-3), **SS** (4-6), **SSS** (7-9) y **Nation ×2** (dios 10).
- **El arma legendaria de Isekai Creatures** (`IsekaiWeapon_ArchangelsWrath`), mediante la tabla `IsekaiWeaponDrops` del propio addon, con su carta de aviso: probabilidad de **15 % (dios 1) a 71 % (dios 9)**, y **100 % con el Dios Supremo**.

### Botín garantizado por dios

| # | Espada (Melee) | Arco (Ranged) | Anillo (Mage) | Collar | Cofre |
|---:|---|---|---|---|---|
| 1 | `IsekaiGodRelic_Melee_TierOne` | `IsekaiGodRelic_Ranged_TierOne` | `IsekaiGodRelic_Mage_TierOne` | `IsekaiGodRelic_Amulet_TierOne` | Bronce ×1 |
| 2 | `IsekaiGodRelic_Melee_TierTwo` | `IsekaiGodRelic_Ranged_TierTwo` | `IsekaiGodRelic_Mage_TierTwo` | `IsekaiGodRelic_Amulet_TierTwo` | Bronce ×1 |
| 3 | `IsekaiGodRelic_Melee_TierThree` | `IsekaiGodRelic_Ranged_TierThree` | `IsekaiGodRelic_Mage_TierThree` | `IsekaiGodRelic_Amulet_TierThree` | Bronce ×1 |
| 4 | `IsekaiGodRelic_Melee_TierFour` | `IsekaiGodRelic_Ranged_TierFour` | `IsekaiGodRelic_Mage_TierFour` | `IsekaiGodRelic_Amulet_TierFour` | Plata ×1 |
| 5 | `IsekaiGodRelic_Melee_TierFive` | `IsekaiGodRelic_Ranged_TierFive` | `IsekaiGodRelic_Mage_TierFive` | `IsekaiGodRelic_Amulet_TierFive` | Plata ×1 |
| 6 | `IsekaiGodRelic_Melee_TierSix` | `IsekaiGodRelic_Ranged_TierSix` | `IsekaiGodRelic_Mage_TierSix` | `IsekaiGodRelic_Amulet_TierSix` | Plata ×1 |
| 7 | `IsekaiGodRelic_Melee_TierSeven` | `IsekaiGodRelic_Ranged_TierSeven` | `IsekaiGodRelic_Mage_TierSeven` | `IsekaiGodRelic_Amulet_TierSeven` | Oro ×1 |
| 8 | `IsekaiGodRelic_Melee_TierEight` | `IsekaiGodRelic_Ranged_TierEight` | `IsekaiGodRelic_Mage_TierEight` | `IsekaiGodRelic_Amulet_TierEight` | Oro ×1 |
| 9 | `IsekaiGodRelic_Melee_TierNine` | `IsekaiGodRelic_Ranged_TierNine` | `IsekaiGodRelic_Mage_TierNine` | `IsekaiGodRelic_Amulet_TierNine` | Oro ×1 |
| 10 | `IsekaiGodRelic_Melee_TierTen` | `IsekaiGodRelic_Ranged_TierTen` | `IsekaiGodRelic_Mage_TierTen` | `IsekaiGodRelic_Amulet_TierTen` | **Jade ×2** |

### Especialización por clase

| Clase | Objeto | Efecto |
|---|---|---|
| **Melee** | Espada de dios | Tool `Cut+Stab`, poder `45 + 12 × nivel`, penetración `0.80 + 0.015 × nivel`, bonos de hit/dodge. |
| **Ranged** | Arco de dios | `Verb_Shoot`, alcance `30 + 2 × nivel`, proyectil propio con daño `40 + 30 × nivel`. |
| **Mage** | Anillo de dios | `CompProperties_Artefact`: lanza un hechizo de Mana Odyssey a **nivel 10**, potencia `1 + 0.4 × nivel`, cargas `3 + nivel`, recarga 6 h. |
| **Soporte** | Collar de dios | `ArmorRating_Sharp/Blunt` y `MoveSpeed` crecientes. |

Los hechizos de los anillos, de menor a mayor nivel:

`Fireball` → `Chain Lightning` → `Sunburst` → `Mana Bomb` → `Black Hole` → `Cataclysm` → `Demolition` → `Ground Zero` → `Cluster Star` → `Bombardment`.

Todas las reliquias llevan el tag `IsekaiCreatureArtifact`, por lo que también pueden aparecer en el pool aleatorio de los cofres de Isekai (sobre todo en cofres de jade, por su `techLevel=Ultra`).

![Espada reliquia](docs/images/relic_melee.png)
![Anillo mágico](docs/images/relic_ring.png)
![Cofre de jade](docs/images/chest_jade.png)

---

## Estructura del repositorio

```
About/About.xml              Dependencias y carga
Defs/Races/                  10 ThingDefs de raza
Defs/Kinds/                  10 PawnKindDefs
Defs/Items/                  40 reliquias + 10 proyectiles
Defs/Hediffs/                Ascensión (escala de dificultad por dioses caídos)
Languages/Spanish/           Textos en español
Source/Startup.cs            Registro de rangos, parches Harmony, hook de muerte
Source/GodChainComponent.cs  Quest chain y conteo de muertes
Source/Ascension.cs          Aplica el hediff de Ascensión al nacer cada dios
Source/GodLoot.cs            Botín: reliquias + Isekai Creatures + cofres
Source/BossMagic.cs          Hechizos extra y alcance de los dioses
Source/SpawnGuard.cs         Respaldo de spawn en el sitio de la quest
Source/ChainInstaller.cs     Instala el componente en partidas ya empezadas
Source/ref/                  DLLs de referencia para recompilar
Assemblies/                  DLL compilado
docs/images/                 Imágenes del README
LEEME.txt                    Instrucciones rápidas
```

## Estado

**Hay que recompilar** (`dotnet build Source/IsekaiDiosesAlados.csproj`): el `Assemblies/IsekaiDiosesAlados.dll` incluido en versiones anteriores no contiene estos cambios. XML validado y firmas de las APIs de Isekai y Mana Odyssey comprobadas contra los DLL de `Source/ref/`. Sin prueba en partida real todavía; si aparece un error en el log con el prefijo `[Isekai Dioses Alados]`, adjúntalo para corregirlo.
