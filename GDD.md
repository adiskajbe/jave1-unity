# GDD – Rruga e Energjisë

## 1. Titulli dhe zhanri
**Titulli i përkohshëm:** Rruga e Energjisë  
**Zhanri:** Platformer 3D me elemente puzzle  
**Platforma:** PC

## 2. Fjalia e ngritjes (Pitch)
Lojtari kalon një nivel me pengesa, mbledh tri bateri dhe arrin te porta e daljes.

## 3. Loja bazë (Core Loop)
Nis në Start → eksploron rrugën → shmang pengesat dhe mbledh bateritë → arrin në Finish.

## 4. Mekanikat
- Lëvizja e lojtarit në një nivel 3D.
- Mbledhja e tri baterive.
- Kalimi nëpër platforma dhe korridore.
- Shmangia e pengesave.
- Arritja te porta e Finish-it pasi të mblidhen bateritë.

## 5. Kontrollet

| Veprimi | Kontrolli i planifikuar |
|---|---|
| Lëviz përpara/prapa | W / S |
| Lëviz majtas/djathtas | A / D |
| Kërce | Space |

*Kontrollet janë pjesë e dizajnit; programimi i lëvizjes nuk kërkohet në këtë prototip.*

## 6. Kushtet e fitores/humbjes
**Fitore:** Lojtari mbledh tri bateritë dhe arrin te Finish.  
**Humbje:** Lojtari bie nga rruga ose nuk arrin ta përfundojë nivelin.

## 7. Stili vizual
Prototipi përdor forma të thjeshta gri, pa tekstura dhe pa grafikë të avancuar. Referencat ndihmojnë për projektimin e rrugës dhe pengesave:

- *Portal 2* — referencë për dhomat dhe rrugët e puzzle-ve: [burimi](https://store.steampowered.com/app/620/Portal_2/)
- *Super Mario 3D World* — referencë për platformat dhe lexueshmërinë e nivelit: [burimi](https://supermario3dworld.nintendo.com/)

## 8. Plani
**Java 7:** Përfundojmë rrugën Whitebox me Start, Finish, platforma, mure dhe pengesa.  
**Java 14:** Rishikojmë nivelin pas testimit, përmirësojmë pjesët e paqarta dhe përgatisim dorëzimin.
