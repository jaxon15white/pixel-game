Add-Type -AssemblyName System.Drawing

$palette = @{
  '.' = $null
  'K' = [System.Drawing.Color]::FromArgb(255, 22, 24, 38)
  'S' = [System.Drawing.Color]::FromArgb(255, 244, 206, 166)
  'H' = [System.Drawing.Color]::FromArgb(255, 46, 184, 168)
  'T' = [System.Drawing.Color]::FromArgb(255, 26, 122, 112)
  'C' = [System.Drawing.Color]::FromArgb(255, 242, 228, 196)
  'B' = [System.Drawing.Color]::FromArgb(255, 122, 78, 46)
  'D' = [System.Drawing.Color]::FromArgb(255, 48, 42, 58)
  'E' = [System.Drawing.Color]::FromArgb(255, 28, 24, 36)
  'R' = [System.Drawing.Color]::FromArgb(255, 214, 64, 74)
  'Q' = [System.Drawing.Color]::FromArgb(255, 150, 36, 48)
  'O' = [System.Drawing.Color]::FromArgb(255, 232, 122, 62)
  'F' = [System.Drawing.Color]::FromArgb(255, 176, 78, 36)
  'W' = [System.Drawing.Color]::FromArgb(255, 255, 244, 220)
  'G' = [System.Drawing.Color]::FromArgb(255, 62, 122, 86)
  'J' = [System.Drawing.Color]::FromArgb(255, 36, 82, 58)
  'Y' = [System.Drawing.Color]::FromArgb(255, 232, 186, 92)
  'V' = [System.Drawing.Color]::FromArgb(255, 186, 140, 54)
  'N' = [System.Drawing.Color]::FromArgb(255, 36, 64, 112)
  'L' = [System.Drawing.Color]::FromArgb(255, 126, 196, 64)
  'X' = [System.Drawing.Color]::FromArgb(255, 78, 150, 42)
  'P' = [System.Drawing.Color]::FromArgb(255, 210, 240, 140)
  'M' = [System.Drawing.Color]::FromArgb(255, 72, 160, 78)
  'Z' = [System.Drawing.Color]::FromArgb(255, 255, 214, 96)
  'U' = [System.Drawing.Color]::FromArgb(255, 90, 96, 120)
  'A' = [System.Drawing.Color]::FromArgb(255, 18, 64, 40)
  'I' = [System.Drawing.Color]::FromArgb(255, 74, 42, 22)
}

function Sprite([string]$name, [string[]]$rows) {
  $w = $rows[0].Length
  foreach ($row in $rows) {
    if ($row.Length -ne $w) { throw "$name row width $($row.Length) != $w : [$row]" }
    foreach ($ch in $row.ToCharArray()) {
      if (-not $palette.ContainsKey([string]$ch)) { throw "$name uses unknown palette key '$ch' in [$row]" }
    }
  }
  [pscustomobject]@{ Name = $name; Rows = $rows; Width = $w; Height = $rows.Count }
}

$hero = Sprite 'Hero' @(
  '....DDDDDD......'
  '..DDDDDDDDDD....'
  'DDDDDDDDDDDDD...'
  '..UUUUUUUUUU....'
  '...SSSSSSSSS....'
  '...SSSSSSEES....'
  '...SSSSSSSSS..I.'
  '..BBBBBBBBBBB.I.'
  '..BBBBBBBBBBBBI.'
  '..BBBBBBBBBBBBI.'
  '..BBBBBBBBBBBBI.'
  '..BBBBBBBBBBB.I.'
  '...AAAAAAAAAA.I.'
  '...AAAAAAAAAA.I.'
  '...AAA....AAA.I.'
  '...AAA....AAA.I.'
  '..DDDDD...DDDD..'
  '..DDDDD...DDDD..'
)

$fox = Sprite 'Companion' @(
  '................'
  '................'
  '..OO......M.....'
  '.KOOK....MM.....'
  '.KOOOK...M......'
  '.KOOOOOOOK......'
  '.KOOWEEWOOK.....'
  '.KOOOOOOOOOK....'
  '..KOOOOOOOK.....'
  '...KOOOOOK......'
  '....KWWWWK......'
  '...KWWWWWWK.....'
  '...KFWWWWWFK....'
  '....KDDDDK......'
  '.....KDDK.......'
  '................'
  '................'
  '................'
)

$guide = Sprite 'Guide' @(
  '.....YYYYY......'
  '...YYYYYYYYY....'
  '.YYYYYYYYYYYY...'
  '.....VVYYYY.....'
  '.....GGGGGG.....'
  '....GGGGGGGG....'
  '....GGSSSSSG....'
  '....GGSSSESG....'
  '....GGSSSSSG....'
  '.....GGKKGG.....'
  '....GGGGGGGG....'
  '...GGGGGGGGGG.Y.'
  '...GGGGGGGGGG.Y.'
  '....GGGGGGGG..Y.'
  '....GGGGGGGG..V.'
  '.....GG..GG.....'
  '....DDD..DDD....'
)

$rival = Sprite 'Rival' @(
  '.....QQQQQQ.....'
  '....QRRRRRRQ....'
  '....QRRRRRRQ....'
  '...QRRSSSSRQ....'
  '...QRRSSSSRQ....'
  '...QRRSSSSRQ....'
  '....QSSUUSSQ....'
  '.....NNNNNN.....'
  '....NNNNNNNN....'
  '...NNNNNNNNNN...'
  '...NNNRRNNNNN...'
  '...NNNNNNNNNN...'
  '....NNNNNNNN....'
  '.....NN..NN.....'
  '.....DD..DD.....'
  '.....DD..DD.....'
  '....DDD..DDD....'
  '....DD....DD....'
)

$slime = Sprite 'Slime' @(
  '................'
  '................'
  '................'
  '................'
  '................'
  '......XXXX......'
  '....XXLLLLXX....'
  '...XLLLLLLLLX...'
  '..XLLLPLLLLLLX..'
  '..XLLEEELLLLX...'
  '..XLLLLLLLLLX...'
  '...XLLLLLLLLX...'
  '....XXLLLLXX....'
  '.....XLLLLX.....'
  '......XXXX......'
  '................'
  '................'
  '................'
)

# ---- World tiles and props (16 px tiles, buildings drawn at 2x in Unity) ----

$grass = Sprite 'Grass' @(
  'LLLLLLLLLLLLLLLL'
  'LLLXLLLLLLXLLLLL'
  'LLLXLLLLLLXLLLLL'
  'LLLLLLLAALLLLLLL'
  'LXLLLLLLLLLLXLLL'
  'LXLLLLLLLLLLXLLL'
  'LLLLLLXLLLLLLLLL'
  'LAALLLLXLLLLLLLL'
  'LLLLLLLLLLLLXLLL'
  'LLXLLLLLLLLXLLLL'
  'LLXLLLLLLLLXLLLL'
  'LLLLLLLAALLLLLLL'
  'LLLLXLLLLLLLLLLL'
  'LLLLXLLLLLLXLLLL'
  'LLLLLLLLLLXLLLLL'
  'LLLLLLLLLLLLLLLL'
)

$path = Sprite 'Path' @(
  'BBBBBBBBBBBBBBBB'
  'BBBBFBBBBBBBFBBB'
  'BBBBFBBBBBBBFBBB'
  'BBBBBBBBBIBBBBBB'
  'BFBBBFBBBBBBBBBB'
  'BFBBBFBBBBIBBBBB'
  'BBBBBBBBBBBBBFBB'
  'BBBIFBBBBBBBBBBB'
  'BBBBBBBBBBBBBIBB'
  'BBFBBBBBFBBBBBBB'
  'BBFBBBBBFBBBFBBB'
  'BBBBBBBBBBBBBFBB'
  'BBBBIBBBBBBBBBBB'
  'BBBBBFBBBBBFBBBB'
  'BBBBBFBBBBBFBBBB'
  'BBBBBBBBBBBBIBBB'
)

$tree = Sprite 'Tree' @(
  '......GGGG......'
  '....GGGGGGGG....'
  '...GLLGGGGGGG...'
  '..GLLLGGGGGGGG..'
  '.GGLLLGGGGGGJJG.'
  '.GLLLLLGGGGGJJJ.'
  'GGLLLLLGGGGGJJJG'
  'GGLLLLGGGGGGJJJG'
  'GGGLLLGGGGGJJJJG'
  'GGGLGGGGGGGJJJJG'
  '.GGGGGGGGGGJJJJ.'
  '.GGGGGGGGGJJJJJ.'
  '..GGGGGGJJJJJJ..'
  '...GGGGJJJJJJ...'
  '.....GGJJJJ.....'
  '......BBBI......'
  '......BBBI......'
  '......BBBI......'
  '.....BBBBI......'
  '.....BBBBI......'
  '.....BBBBI......'
  '....BBBBIBBB....'
)

$house = Sprite 'House' @(
  '............RR............'
  '..........RRRRRR..........'
  '.........RRRRRRRR.........'
  '........RRRRRRRRRR........'
  '.......RRRRRRRRRRRR.......'
  '......RRRRRRRRRRRRRR......'
  '.....RRRRRRRRRRRRRRRR.....'
  '....RRRRRRRRRRRRRRRRRR....'
  'QQQQQQQQQQQQQQQQQQQQQQQQQQ'
  'BBBBBBBBBBBBBBBBBBBBBBBBBB'
  'BCCCCCCCCCCCCCCCCCCCCCCCCB'
  'BCCCDDDDCCCCCCCCCCDDDDCCCB'
  'BCCCDYYDCCCCCCCCCCDYYDCCCB'
  'BCCCDDDDCCCCCCCCCCDDDDCCCB'
  'BCCCCCCCCCCBBBBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
  'BCCCCCCCCCCBIIBCCCCCCCCCCB'
)

$store = Sprite 'Store' @(
  '..............RR..............'
  '............RRRRRR............'
  '...........RRRRRRRR...........'
  '..........RRRRRRRRRR..........'
  '.........RRRRRRRRRRRR.........'
  '........RRRRRRRRRRRRRR........'
  '.......RRRRRRRRRRRRRRRR.......'
  '.....RRRRRRRRRRRRRRRRRRRR.....'
  'RRRWWWRRRWWWRRRWWWRRRWWWRRRWWW'
  'BBBBBBBBBBBBBBBBBBBBBBBBBBBBBB'
  'BCCCCCCCCCCVVVVVVCCCCCCCCCCCCB'
  'BCCCCCCCCCCVYYYYVCCCCCCCCCCCCB'
  'BCCCCCCCCCCVVVVVVCCCCCCCCCCCCB'
  'BCCCCCCCCCCCCCCCCCCCCCCCCCCCCB'
  'BCCCCCCCCCCCBBBBBBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCDYYDCCCCBIIIIBCCCCDYYDCCCB'
  'BCCCDYYDCCCCBIIIIBCCCCDYYDCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
  'BCCCCCCCCCCCBIIIIBCCCCCCCCCCCB'
)

$well = Sprite 'Well' @(
  '......RRRRRR......'
  '....RRRRRRRRRR....'
  '..RRRRRRRRRRRRRR..'
  'QQQQQQQQQQQQQQQQQQ'
  '..BB....II....BB..'
  '........YY........'
  '........YY........'
  '..BB..........BB..'
  '..BB..........BB..'
  '..BB..........BB..'
  '..BB..........BB..'
  '..BB..........BB..'
  '.UUUUUUUUUUUUUUUU.'
  '.UUUUUUUUUUUUUUUU.'
  '.UUUUDDDDDDDDUUUU.'
  '.UUUDDDDDDDDDDUUU.'
  '.UUUDDDDDDDDDDUUU.'
  '.UUUUUUUUUUUUUUUU.'
  '..UUUUUUUUUUUUUU..'
  '....UUUUUUUUUU....'
)

$fence = Sprite 'Fence' @(
  'BFB..........BFB'
  'BFB..........BFB'
  'BFB..........BFB'
  'BFB..........BFB'
  'BBBBBBBBBBBBBBBB'
  'BBBBBBBBBBBBBBBB'
  'BFB..........BFB'
  'BFB..........BFB'
  'BBBBBBBBBBBBBBBB'
  'BBBBBBBBBBBBBBBB'
  'BFB..........BFB'
  'BFB..........BFB'
)

$flower = Sprite 'Flower' @(
  '.PPPP.'
  'PYYYYP'
  'PYYYYP'
  '.PPPP.'
  '......'
  '......'
)

# ---- Bad animals of the wilderness ----

$bear = Sprite 'Bear' @(
  '...........KKK.KKK..'
  '..........KBK.KBK...'
  '......KKKKKBBBBBBK..'
  '...KKKBBBBBBEEBBBK..'
  '..KBBBBBBBBFFFFKKK..'
  '..KBBBBBBBBFFFFK....'
  '..KBBBBBBBBBBBBK....'
  '.KBBBBBBBBBBBBBBK...'
  '.KBBBBBBBBBBBBBBK...'
  '.KBBBBBBBBBBBBBBK...'
  '.KBBBBBBBBBBBBBBK...'
  '.KBBBBBK.KK.KBBBBK..'
  '.KBBBBBK.KK.KBBBBK..'
  '.KBBBBBK.KK.KBBBBK..'
)

$wolf = Sprite 'Wolf' @(
  '...........KK.KK..'
  '.KK........UUUUUK.'
  '.KKK.KKKKKUUUUUEK.'
  '..KKKKUUUUUUUUUUK.'
  '..KUUUUUUUUUUUUUK.'
  '..KUUUUUUUUUUUUUK.'
  '..KUUUUUUUUUUUUUK.'
  '..KKUUUKKKKUUUKK..'
  '..KUUK....KUUK....'
  '..KUUK....KUUK....'
  '..KUUK....KUUK....'
  '.KKKKK....KKKKK...'
)

# ---- Effects and HUD icons ----

$spark = Sprite 'Spark' @(
  '..W..'
  '.WWW.'
  'WWWWW'
  '.WWW.'
  '..W..'
)

$heart = Sprite 'Heart' @(
  '.WW...WW.'
  'WWWW.WWWW'
  'WWWWWWWWW'
  'WWWWWWWWW'
  '.WWWWWWW.'
  '..WWWWW..'
  '...WWW...'
  '....W....'
)

$coin = Sprite 'Coin' @(
  '..YYYY..'
  '.YZZZZY.'
  'YZZZZZZY'
  'YZZVVZZY'
  'YZZVVZZY'
  'YZZZZZZY'
  '.YZZZZY.'
  '..YYYY..'
)

# ---- Area 2: Darkling Woods animals, and the travel gate ----

$boar = Sprite 'Boar' @(
  '...............KK.'
  '.KK.......KKKKKK..'
  '..KKK..KKKFFFFFFK.'
  '..KKKKKKFFFFFEFK..'
  '..KFFFFFFFFFFFFFK.'
  '..KFFFFFFFWWFFK...'
  '..KFFFFFFFFFFFK...'
  '..KFFFK.KK.KFFFK..'
  '..KFFFK.KK.KFFFK..'
  '.KKKKK.KK.KKKKK...'
)

$wasp = Sprite 'Wasp' @(
  '.WW......WW.'
  '.WWW....WWW.'
  '..KYYYYYK...'
  '..KKYYKYEK..'
  '..KYYYYYYK..'
  '..KKYYKKYK..'
  '...KYYK.....'
  '....KK......'
)

$gate = Sprite 'Gate' @(
  'BBBBBBBBBBBBBBBB'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'BBBBBBBBBBBBBBBB'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'BBBBBBBBBBBBBBBB'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'B..II..II..II..B'
  'BBBBBBBBBBBBBBBB'
)

# ---- Area 2: goblin warbands, the wand thief, benches and pickups ----

$goblin = Sprite 'Goblin' @(
  '..KK......KK....'
  '..KMK....KMK....'
  '..KMMKKKKMMK....'
  '..KMMMMMMMMK....'
  '..KMMEEMMK......'
  '..KMMMMMMKK.....'
  '..KMMMMMMMK.....'
  '.KDDDDDDDDK.....'
  '.KDDDDDDDDK.....'
  '.KMMK.KMMK......'
  '.KMMK.KMMK......'
)

$goblinmace = Sprite 'GoblinMace' @(
  '..KK........KK...B'
  '..KMK......KMK.BBB'
  '..KMMKKKKMMK...BBB'
  '..KMMMMMMMK...II..'
  '..KMMEEMMK....II..'
  '..KMMMMMMKK...II..'
  '.KDDDDDDDK....II..'
  '.KDDDDDDDK........'
  '.KDDDDDDDK........'
  '.KMMK.KMMK........'
  '.KMMK.KMMK........'
)

$goblinarcher = Sprite 'GoblinArcher' @(
  '..KK......KK....'
  '..KMK.....KMK...'
  '..KMMKKKKMMK....'
  '..KMMMMMMMK.....'
  '..KMMEEMMK......'
  '..KMMMMMMKK.....'
  '..KMMMMMMKK.B...'
  '.KDDDDDDDDK.B...'
  '.KDDDDDDDDKIB...'
  '.KDDDDDDDDKIB...'
  '.KDDDDDDDDKB....'
  '.KMMK.KMMK......'
)

$wandgoblin = Sprite 'WandGoblin' @(
  '..KK......KK....'
  '..KMK.....KMK...'
  '..KMMKKKKMMK....'
  '..KMMMMMMMK.....'
  '..KMMEEMMK......'
  '..KMMMMMMKK.I...'
  '.KDDDDDDDDK.I...'
  '.KDDDDDDDDK.I...'
  '.KDDDDDDDDK.I...'
  '.KDDDDDDDDK.....'
  '.KMMK.KMMK......'
)

$bench = Sprite 'Bench' @(
  '....................'
  '...BBBBBBBBBBBBBB...'
  '...BFFFFFFFFFFFFB...'
  '...BBBBBBBBBBBBBB...'
  '....................'
  '..BBBBBBBBBBBBBBBB..'
  '..FFFFFFFFFFFFFFFF..'
  '..BBBBBBBBBBBBBBBB..'
  '....BB........BB....'
  '....BB........BB....'
)

$bag = Sprite 'Bag' @(
  '...II...'
  '..I..I..'
  '..BBBB..'
  '.BFFFFB.'
  'BFFFFFFB'
  'BFFFFFFB'
  '.BFFFFB.'
  '..BBBB..'
)

$arrow = Sprite 'Arrow' @(
  'IIIIIWWW'
)

$key = Sprite 'Key' @(
  '..YYYY....'
  '.YY..YY...'
  '..YYYYYYY.'
  '.......Y.Y'
  '.......YYY'
)

# ---- Background: tall pine silhouettes for the parallax forest wall ----

$bgtree = Sprite 'BgTree' @(
  '.......JJ.......'
  '......JJJJ......'
  '......JJJJ......'
  '.....JJJJJJ.....'
  '.....JJJJJJ.....'
  '....JJJJJJJJ....'
  '....JJJJJJJJ....'
  '...JJJJJJJJJJ...'
  '...JAJJJJJJJJ...'
  '...JJJJJJJJJJ...'
  '..JJJJJJJJJJJJ..'
  '..JJJJJAJJJJJJ..'
  '..JJJJJJJJJJJJ..'
  '.JJJJJJJJJJJJJJ.'
  '.JJAJJJJJJJJJJJ.'
  '.JJJJJJJJJJJJJJ.'
  'JJJJJJJJJJJJJJJJ'
  'JJJJJAJJJJJJJJJJ'
  'JJJJJJJJJJJJJJJJ'
  '.JJJJJJJJJJJJJJ.'
  '.......II.......'
  '.......II.......'
  '.......II.......'
  '.......II.......'
)

$Sprites = @($hero, $fox, $guide, $rival, $slime, $grass, $path, $tree, $house, $store, $well, $fence, $flower, $bear, $wolf, $spark, $heart, $coin, $boar, $wasp, $gate, $goblin, $goblinmace, $goblinarcher, $wandgoblin, $bench, $bag, $arrow, $key, $bgtree)
