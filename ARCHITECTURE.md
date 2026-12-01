# Architektūra
Techin.Gameplay yra vykdymo C# modulis, naudojantis Unity Input System ir 3D Physics. ExplorerController valdo CharacterController, greitėjimą, šlaitus, pasukimą, ištvermę ir kritimo atstatymą. Pasirinktinis Animator priima float Speed. IsometricCamera seka veikėją LateUpdate, valdo ortografinį dydį. Kameros yaw taip pat lemia judėjimo bazę.
ProximityTarget atrenka pasiekiamą MarketVendor pagal atstumą ir tiesioginį matomumą. MarketAdventure valdo dialogą, inventorių, gebėjimus, d20 atlygį ir LT/EN sąsają. Esami PlayerPrefs raktai TECHIN.WinterMarket.v1 ir TECHIN.Language išlaikyti. Grafikos profiliai yra ProjectSettings ir Assets/Settings.
Assets/Tests/EditMode tikrina kameros bazę, sąveikos atstumą, sienas ir prototipo turinį. IsometricLab yra izoliuota bandymų scena su tikru valdikliu, kiosku, siena ir 15° rampa.

ExplorerInput skaito klaviatūrą ir analoginę pultelio svirtį. ExplorerController naudoja ExplorerCamera.GroundDirection ir valdo CharacterController kapsulę. Keičiant projekciją galima priskirti kitą ExplorerCamera komponentą. Kamera valdo žymeklį, o perspektyvinis režimas gali naudoti Perspective Fov. IsometricCamera naudoja ortografinį dydį. ExplorerStamina valdo bėgimo sąnaudas, atsigavimą ir išsekimo slenkstį. MarketAdventure.BlocksInput sustabdo veikėjo ir kameros įvestį meniu metu.

WallDissolve atvaizduoja 256 × 256 ortografinį pasaulio fragmentą ties veikėju. Gylio testas ir apskrita kaukė su 80 % skaidrumu rodo šį vaizdą tik ant veikėją užstojančių paviršių. Pagrindinės kameros kirpimo plokštuma išlieka stabili.
