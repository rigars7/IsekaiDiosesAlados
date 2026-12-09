# ISEKAI DIOSES ALADOS

**Versión: 2.0.0** (`About.xml`, `AssemblyVersion` y `FileVersion` del DLL coinciden).

**10 jefes finales alados de poder creciente para RimWorld 1.7**, construidos sobre Isekai RPG Leveling, Isekai Creatures, Isekai Dungeons y Mana Odyssey. Compatible con RimWorld Multiplayer.

## Historial de versiones

- **2.0.0** – Cadena de misiones corregida (usa `Pawn.kindDef`), respaldo de spawn en el sitio, botín al morir, instalación del componente en partidas ya cargadas, 10 dioses como `isBoss` con vida ×10 creciente, hechizos Light completos (Prismatic Cage, Sunburst, Sword of Heaven, Advent, Mana Domain: Elysium) y alcance ampliado por nivel.
- **1.0** – Versión inicial (sin probar): quests, jefes y botín por clase.

![Dios alado (arte base del Arcángel de Isekai Creatures)](docs/images/god_archangel.png)

> Las ilustraciones de este repositorio son las texturas que el mod reutiliza de Isekai Creatures, Isekai Dungeons y Mana Odyssey. Repositorio privado, uso personal.

---

## Concepto

Una cadena de diez encounters. Cada dios es más grande, más resistente y lanza magia de mayor nivel que el anterior. Todos tienen **ataque de área de gran radio** y armadura Alta: pensados para ser un desafío de final de juego, no carne de cañón.

- **Razas**: derivadas de `IsekaiArchangel_RaceBase`, por lo que heredan `RaceMagic` de Mana Odyssey (afinidad Light) y son magos incluso sin serlo.
- **Rangos**: registrados en código como **SSS** (dioses 1-8) y **Nation** (dioses 9-10) mediante `AuthoredCreatureRanks.Register`.
- **Ataques**: espada celestial + lanza de luz, y un `CompProperties_AoeStrike` con radio `7 + nivel` y daño `60 + 22 × nivel`.
- **Evento**: quest de cacería de sitio en el mapa mundial, creada por el worker propio de Isekai. La primera está disponible desde el día 1, **sin vencimiento** hasta que la aceptes. Tras matar a un dios, la siguiente aparece **7 días después**, con 14 días para aceptarla.

## Mods obligatorios

Para que funcione correctamente **deben estar activos**:

1. **Harmony** (`brrainz.harmony`)
2. **Isekai RPG Leveling** (`JellyCreative.IsekaiLeveling`) – base de rangos, quests y hechizos.
3. **ISEKAI CREATURES ADD-ON** (`Poupun.IsekaiCreaturesAddon`) – raza base del Arcángel y tabla de rangos.
4. **ISEKAI DUNGEONS ADD-ON** (`Poupun.IsekaiDungeonsAddon`) – cofres y sistema de reel.
5. **MANA ODYSSEY** (`JellyCreative.AManaOdyssey`) – magia, hechizos y anillos artefacto.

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

Toda la lógica de la cadena (creación de quests, avance y recompensas) se ejecuta **solo en el host** (`Multiplayer.IsHost`). Los sitios, pawns y objetos se crean con `PawnGenerator.GeneratePawn`, `GenSpawn.Spawn` y el flujo de quests vanilla, que RimWorld Multiplayer ya sincroniza. No hay estados propios que sincronizar a mano.

Además, `Source/SpawnGuard.cs` añade una segunda pasada en `Map.FinalizeInit`: llama al hook de Isekai y, si por cualquier motivo el jefe no está en el mapa del sitio, lo genera directamente allí. Esto evita que una quest se complete con el sitio vacío.

La cadena avanza con la muerte del jefe (cotejando `Pawn.kindDef`, no `Pawn.def`, que es la raza). Si una quest termina por vencimiento o fallo sin que se registrara la muerte, `GodChainComponent` también la cierra y programa la siguiente 7 días después, para que la cadena nunca se quede parada.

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
- **Alcance**: `SpellContext.Range` se multiplica por `1 + 0,5 × nivel` y recibe `+6 × nivel` celdas, para que peleen a distancia. El rango crece con cada eslabón.
- **Jefes de mundo**: `isBoss=true` en los 10 `PawnKindDef`, `combatPower` de 3700 a 11800 (elegibles para el sistema de world boss de Isekai) y spawn en sitios del mapa mundial.

---

## Drop table

El botín se genera **al morir el dios**, desde código del host con `GenPlace.TryPlaceThing` (camino vanilla sincronizado por MP). Se dejó de usar `fixedInventory` porque un inventario grande puede hacer fallar `PawnGenerator` y dejar el sitio de la quest vacío. Además, el cofre utiliza el sistema de reel de Isekai Dungeons y puede contener **cualquier arma/armadura forjable** de la partida, con sesgo por grado técnico del cofre.

### Botín garantizado por dios

| # | Espada (Melee) | Arco (Ranged) | Anillo (Mage) | Collar | Cofre |
|---:|---|---|---|---|---|
| 1 | `IsekaiGodRelic_Melee_T1` | `IsekaiGodRelic_Ranged_T1` | `IsekaiGodRelic_Mage_T1` | `IsekaiGodRelic_Amulet_T1` | Bronce ×1 |
| 2 | `IsekaiGodRelic_Melee_T2` | `IsekaiGodRelic_Ranged_T2` | `IsekaiGodRelic_Mage_T2` | `IsekaiGodRelic_Amulet_T2` | Bronce ×1 |
| 3 | `IsekaiGodRelic_Melee_T3` | `IsekaiGodRelic_Ranged_T3` | `IsekaiGodRelic_Mage_T3` | `IsekaiGodRelic_Amulet_T3` | Bronce ×1 |
| 4 | `IsekaiGodRelic_Melee_T4` | `IsekaiGodRelic_Ranged_T4` | `IsekaiGodRelic_Mage_T4` | `IsekaiGodRelic_Amulet_T4` | Plata ×1 |
| 5 | `IsekaiGodRelic_Melee_T5` | `IsekaiGodRelic_Ranged_T5` | `IsekaiGodRelic_Mage_T5` | `IsekaiGodRelic_Amulet_T5` | Plata ×1 |
| 6 | `IsekaiGodRelic_Melee_T6` | `IsekaiGodRelic_Ranged_T6` | `IsekaiGodRelic_Mage_T6` | `IsekaiGodRelic_Amulet_T6` | Plata ×1 |
| 7 | `IsekaiGodRelic_Melee_T7` | `IsekaiGodRelic_Ranged_T7` | `IsekaiGodRelic_Mage_T7` | `IsekaiGodRelic_Amulet_T7` | Oro ×1 |
| 8 | `IsekaiGodRelic_Melee_T8` | `IsekaiGodRelic_Ranged_T8` | `IsekaiGodRelic_Mage_T8` | `IsekaiGodRelic_Amulet_T8` | Oro ×1 |
| 9 | `IsekaiGodRelic_Melee_T9` | `IsekaiGodRelic_Ranged_T9` | `IsekaiGodRelic_Mage_T9` | `IsekaiGodRelic_Amulet_T9` | Oro ×1 |
| 10 | `IsekaiGodRelic_Melee_T10` | `IsekaiGodRelic_Ranged_T10` | `IsekaiGodRelic_Mage_T10` | `IsekaiGodRelic_Amulet_T10` | **Jade ×2** |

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
Defs/Kinds/                  10 PawnKindDefs + fixedInventory
Defs/Items/                  40 reliquias + 10 proyectiles
Defs/Languages/Spanish/      Textos en español
Source/Startup.cs            Registro de rangos + avance de cadena
Source/GodChainComponent.cs  Quest chain (host only)
Source/ref/                  DLLs de referencia para recompilar
Assemblies/                  DLL compilado
docs/images/                 Imágenes del README
LEEME.txt                    Instrucciones rápidas
```

## Estado

Compilado con .NET 10: **0 errores, 0 advertencias**. XML validado. Sin prueba en partida real todavía; si aparece un error en el log con el prefijo `[Isekai Dioses Alados]`, adjúntalo para corregirlo.
