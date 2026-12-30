using System.Text.RegularExpressions;

namespace LiarGame.Api;

public sealed class GameService
{
    private static readonly TimeSpan PlayerInactivityTimeout = TimeSpan.FromMinutes(15);
    private const int PassesBeforeAutomaticVote = 3;
    private const int MaxClueLength = 200;

    internal static readonly GameWord[] StarterWords =
    [

        new("Pizza", "Food", "round", "warm", "shared"),
new("Sushi", "Food", "cold", "fresh", "rolled"),
new("Burger", "Food", "held", "layered", "savory"),
new("Pasta", "Food", "boiled", "sauced", "filling"),
new("Taco", "Food", "folded", "crunchy", "handheld"),
new("Steak", "Food", "grilled", "sliced", "hearty"),
new("Salad", "Food", "crisp", "mixed", "light"),
new("Soup", "Food", "liquid", "bowl", "hot"),
new("Sandwich", "Food", "packed", "lunch", "layered"),
new("Ice Cream", "Food", "frozen", "sweet", "melts"),
new("Chocolate", "Food", "rich", "brown", "smooth"),
new("Pancake", "Food", "flat", "morning", "stacked"),
new("Waffle", "Food", "grid", "warm", "sweet"),
new("Croissant", "Food", "flaky", "baked", "morning"),
new("Bagel", "Food", "dense", "ring", "toasted"),
new("Donut", "Food", "glazed", "round", "sweet"),
new("Apple", "Food", "crisp", "orchard", "handheld"),
new("Banana", "Food", "peeled", "yellow", "soft"),
new("Orange", "Food", "citrus", "peeled", "juicy"),
new("Strawberry", "Food", "red", "small", "sweet"),
new("Watermelon", "Food", "summer", "heavy", "juicy"),
new("Grape", "Food", "bunch", "tiny", "pop"),
new("Pineapple", "Food", "spiky", "tropical", "tart"),
new("Mango", "Food", "tropical", "pit", "sweet"),
new("Avocado", "Food", "green", "creamy", "pit"),
new("Tomato", "Food", "red", "juicy", "sliced"),
new("Potato", "Food", "underground", "starchy", "versatile"),
new("Carrot", "Food", "crunchy", "orange", "root"),
new("Broccoli", "Food", "green", "steamed", "floret"),
new("Spinach", "Food", "leafy", "green", "wilted"),
new("Onion", "Food", "layered", "sharp", "cooked"),
new("Garlic", "Food", "strong", "clove", "savory"),
new("Mushroom", "Food", "earthy", "sliced", "soft"),
new("Cheese", "Food", "aged", "melted", "dairy"),
new("Yogurt", "Food", "creamy", "spoon", "chilled"),
new("Butter", "Food", "spread", "rich", "melted"),
new("Egg", "Food", "shell", "morning", "cooked"),
new("Bacon", "Food", "crispy", "salty", "strip"),
new("Sausage", "Food", "linked", "spiced", "grilled"),
new("Chicken", "Food", "roasted", "lean", "common"),
new("Salmon", "Food", "pink", "fillet", "cooked"),
new("Shrimp", "Food", "small", "peeled", "seafood"),
new("Lobster", "Food", "shell", "pricey", "butter"),
new("Crab", "Food", "cracked", "sweet", "coastal"),
new("Oyster", "Food", "slurped", "salty", "shell"),
new("Ramen", "Food", "broth", "slurped", "warm"),
new("Dumpling", "Food", "wrapped", "steamed", "bite"),
new("Curry", "Food", "spiced", "simmered", "aromatic"),
new("Burrito", "Food", "wrapped", "heavy", "filled"),
new("Nachos", "Food", "shared", "melted", "crunchy"),
new("Popcorn", "Food", "light", "salty", "snack"),
new("Pretzel", "Food", "twisted", "salty", "baked"),
new("Cookie", "Food", "baked", "sweet", "crumb"),
new("Brownie", "Food", "dense", "square", "rich"),
new("Cake", "Food", "frosted", "sliced", "celebration"),
new("Pie", "Food", "crust", "sliced", "filled"),
new("Muffin", "Food", "baked", "morning", "cup"),
new("Cereal", "Food", "bowl", "crunchy", "quick"),
new("Oatmeal", "Food", "warm", "thick", "morning"),
new("Toast", "Food", "warm", "crisp", "spread"),
new("Rice", "Food", "grain", "steamed", "side"),
new("Bread", "Food", "loaf", "sliced", "baked"),
new("Noodle", "Food", "long", "boiled", "soft"),
new("Lasagna", "Food", "layered", "baked", "heavy"),
new("Risotto", "Food", "creamy", "stirred", "warm"),
new("Paella", "Food", "pan", "saffron", "shared"),
new("Kebab", "Food", "skewer", "grilled", "spiced"),
new("Falafel", "Food", "fried", "crisp", "round"),
new("Hummus", "Food", "dip", "smooth", "creamy"),
new("Guacamole", "Food", "mashed", "green", "dip"),
new("Salsa", "Food", "chunky", "dip", "zesty"),
new("Pickles", "Food", "sour", "brined", "crunchy"),
new("Olives", "Food", "salty", "small", "pit"),
new("Almond", "Food", "crunchy", "small", "roasted"),
new("Peanut", "Food", "salty", "shell", "snack"),
new("Honey", "Food", "sticky", "golden", "sweet"),
new("Maple Syrup", "Food", "pour", "sweet", "amber"),
new("Jam", "Food", "spread", "sweet", "jar"),
new("Ketchup", "Food", "red", "squeeze", "tangy"),
new("Mustard", "Food", "yellow", "sharp", "spread"),
new("Mayonnaise", "Food", "creamy", "white", "spread"),
new("Soy Sauce", "Food", "salty", "dark", "pour"),
new("Hot Sauce", "Food", "spicy", "drops", "sharp"),
new("Coffee", "Food", "bitter", "warm", "morning"),
new("Tea", "Food", "steeped", "warm", "calm"),
new("Smoothie", "Food", "blended", "thick", "cold"),
new("Lemonade", "Food", "tart", "cold", "summer"),
new("Soda", "Food", "fizzy", "sweet", "canned"),
new("Milkshake", "Food", "thick", "straw", "cold"),
new("Cheesecake", "Food", "creamy", "dense", "chilled"),
new("Tiramisu", "Food", "layered", "soft", "chilled"),
new("Gelato", "Food", "dense", "cold", "scoop"),
new("Macaron", "Food", "delicate", "pastel", "sweet"),
new("Cupcake", "Food", "single", "frosted", "sweet"),
new("Pudding", "Food", "smooth", "spoon", "soft"),
new("Jelly", "Food", "wobbly", "sweet", "fruity"),
new("Marshmallow", "Food", "fluffy", "white", "toasted"),
new("Caramel", "Food", "sticky", "amber", "sweet"),
new("Cinnamon", "Food", "warm", "dust", "spice"),
new("Vanilla", "Food", "classic", "sweet", "scent"),
new("Lion", "Animals", "mane", "proud", "savanna"),
new("Tiger", "Animals", "striped", "stealth", "hunter"),
new("Elephant", "Animals", "massive", "gray", "memory"),
new("Giraffe", "Animals", "tall", "spotted", "leaves"),
new("Zebra", "Animals", "striped", "herd", "plains"),
new("Cheetah", "Animals", "fast", "spotted", "sprint"),
new("Leopard", "Animals", "spotted", "climber", "stealth"),
new("Gorilla", "Animals", "strong", "chest", "forest"),
new("Chimpanzee", "Animals", "clever", "social", "trees"),
new("Kangaroo", "Animals", "pouch", "hop", "tail"),
new("Koala", "Animals", "sleepy", "tree", "gray"),
new("Panda", "Animals", "bamboo", "black", "white"),
new("Polar Bear", "Animals", "white", "ice", "heavy"),
new("Grizzly Bear", "Animals", "claw", "thick", "woods"),
new("Wolf", "Animals", "pack", "howl", "wild"),
new("Fox", "Animals", "sly", "bushy", "orange"),
new("Deer", "Animals", "antler", "graceful", "woods"),
new("Moose", "Animals", "huge", "antler", "northern"),
new("Bison", "Animals", "heavy", "shaggy", "plains"),
new("Rhinoceros", "Animals", "horn", "thick", "charge"),
new("Hippopotamus", "Animals", "river", "heavy", "jaw"),
new("Crocodile", "Animals", "scaly", "jaw", "river"),
new("Alligator", "Animals", "swamp", "flat", "snap"),
new("Snake", "Animals", "slither", "long", "scales"),
new("Cobra", "Animals", "hood", "venom", "rise"),
new("Python", "Animals", "squeeze", "heavy", "coil"),
new("Turtle", "Animals", "shell", "slow", "water"),
new("Tortoise", "Animals", "shell", "land", "old"),
new("Frog", "Animals", "leap", "pond", "green"),
new("Toad", "Animals", "bumpy", "land", "croak"),
new("Shark", "Animals", "fin", "ocean", "teeth"),
new("Whale", "Animals", "huge", "ocean", "breach"),
new("Dolphin", "Animals", "smart", "jump", "pod"),
new("Seal", "Animals", "bark", "flipper", "cold"),
new("Walrus", "Animals", "tusk", "blubber", "arctic"),
new("Penguin", "Animals", "waddle", "tuxedo", "ice"),
new("Octopus", "Animals", "ink", "eight", "smart"),
new("Squid", "Animals", "deep", "tentacle", "fast"),
new("Jellyfish", "Animals", "float", "sting", "clear"),
new("Starfish", "Animals", "five", "cling", "floor"),
new("Seahorse", "Animals", "curl", "tiny", "drift"),
new("Crab", "Animals", "pinch", "sideways", "shell"),
new("Lobster", "Animals", "claw", "bottom", "shell"),
new("Eagle", "Animals", "soar", "sharp", "high"),
new("Hawk", "Animals", "circle", "keen", "dive"),
new("Falcon", "Animals", "fast", "dive", "hunter"),
new("Owl", "Animals", "night", "silent", "wise"),
new("Parrot", "Animals", "bright", "mimic", "beak"),
new("Flamingo", "Animals", "pink", "balance", "tall"),
new("Peacock", "Animals", "feathers", "fan", "proud"),
new("Swan", "Animals", "grace", "white", "lake"),
new("Duck", "Animals", "pond", "paddle", "quack"),
new("Goose", "Animals", "honk", "flock", "migrate"),
new("Chicken", "Animals", "farm", "peck", "eggs"),
new("Rooster", "Animals", "dawn", "crow", "comb"),
new("Turkey", "Animals", "gobble", "fan", "farm"),
new("Ostrich", "Animals", "tall", "sprint", "ground"),
new("Hummingbird", "Animals", "hover", "tiny", "nectar"),
new("Woodpecker", "Animals", "tap", "bark", "beak"),
new("Crow", "Animals", "black", "clever", "flock"),
new("Bat", "Animals", "cave", "night", "wing"),
new("Horse", "Animals", "gallop", "saddle", "mane"),
new("Donkey", "Animals", "stubborn", "bray", "ears"),
new("Camel", "Animals", "hump", "desert", "dry"),
new("Llama", "Animals", "spit", "woolly", "mountain"),
new("Sheep", "Animals", "wool", "flock", "graze"),
new("Goat", "Animals", "climb", "beard", "horn"),
new("Cow", "Animals", "pasture", "graze", "herd"),
new("Pig", "Animals", "mud", "snout", "farm"),
new("Dog", "Animals", "loyal", "bark", "pet"),
new("Cat", "Animals", "purr", "whisker", "agile"),
new("Rabbit", "Animals", "hop", "ears", "soft"),
new("Squirrel", "Animals", "acorn", "tail", "tree"),
new("Beaver", "Animals", "dam", "flat", "wood"),
new("Otter", "Animals", "float", "playful", "river"),
new("Raccoon", "Animals", "mask", "night", "bandit"),
new("Skunk", "Animals", "stripe", "smell", "spray"),
new("Hedgehog", "Animals", "spiny", "curl", "small"),
new("Porcupine", "Animals", "quill", "sharp", "slow"),
new("Sloth", "Animals", "slow", "hang", "tree"),
new("Armadillo", "Animals", "armor", "roll", "dig"),
new("Anteater", "Animals", "snout", "long", "tongue"),
new("Meerkat", "Animals", "stand", "watch", "desert"),
new("Lemur", "Animals", "ring", "jump", "island"),
new("Chameleon", "Animals", "color", "blend", "tongue"),
new("Gecko", "Animals", "stick", "wall", "small"),
new("Iguana", "Animals", "green", "bask", "crest"),
new("Butterfly", "Animals", "wings", "float", "color"),
new("Honeybee", "Animals", "buzz", "hive", "sting"),
new("Ant", "Animals", "colony", "tiny", "carry"),
new("Spider", "Animals", "web", "eight", "crawl"),
new("Scorpion", "Animals", "sting", "desert", "pinch"),
new("Ladybug", "Animals", "spots", "red", "tiny"),
new("Dragonfly", "Animals", "hover", "pond", "thin"),
new("Firefly", "Animals", "glow", "night", "summer"),
new("Mosquito", "Animals", "buzz", "bite", "itch"),
new("Caterpillar", "Animals", "crawl", "leaf", "change"),
new("Snail", "Animals", "shell", "slow", "trail"),
new("Worm", "Animals", "soil", "wiggle", "rain"),
new("Hamster", "Animals", "wheel", "cheek", "small"),
new("Taylor Swift", "Celebrities", "pop", "tour", "guitar"),
new("Beyonce", "Celebrities", "stage", "queen", "vocal"),
new("Rihanna", "Celebrities", "style", "vocal", "brand"),
new("Drake", "Celebrities", "rap", "chart", "north"),
new("Kanye West", "Celebrities", "bold", "studio", "fashion"),
new("Justin Bieber", "Celebrities", "pop", "youth", "chart"),
new("Ariana Grande", "Celebrities", "vocal", "high", "pop"),
new("Billie Eilish", "Celebrities", "whisper", "green", "youth"),
new("Lady Gaga", "Celebrities", "bold", "stage", "costume"),
new("Ed Sheeran", "Celebrities", "acoustic", "red", "ballad"),
new("Adele", "Celebrities", "vocal", "ballad", "soul"),
new("Bruno Mars", "Celebrities", "funk", "dance", "stage"),
new("The Weeknd", "Celebrities", "night", "synth", "vocal"),
new("Dua Lipa", "Celebrities", "disco", "pop", "stage"),
new("Harry Styles", "Celebrities", "fashion", "pop", "charm"),
new("Eminem", "Celebrities", "fast", "rhyme", "gritty"),
new("Snoop Dogg", "Celebrities", "chill", "rap", "voice"),
new("Jay-Z", "Celebrities", "mogul", "rap", "empire"),
new("Kendrick Lamar", "Celebrities", "lyric", "prize", "west"),
new("Elton John", "Celebrities", "piano", "glasses", "knight"),
new("Paul McCartney", "Celebrities", "bass", "band", "legend"),
new("Mick Jagger", "Celebrities", "rock", "stage", "energy"),
new("Michael Jackson", "Celebrities", "dance", "glove", "king"),
new("Madonna", "Celebrities", "icon", "pop", "rebel"),
new("Prince", "Celebrities", "purple", "guitar", "funk"),
new("Whitney Houston", "Celebrities", "power", "vocal", "icon"),
new("Mariah Carey", "Celebrities", "range", "holiday", "diva"),
new("Celine Dion", "Celebrities", "ballad", "power", "stage"),
new("Dolly Parton", "Celebrities", "country", "blonde", "warm"),
new("Willie Nelson", "Celebrities", "braids", "country", "road"),
new("Johnny Cash", "Celebrities", "dark", "deep", "country"),
new("Elvis Presley", "Celebrities", "king", "shake", "retro"),
new("Frank Sinatra", "Celebrities", "smooth", "suit", "croon"),
new("Bob Dylan", "Celebrities", "folk", "poet", "voice"),
new("Bob Marley", "Celebrities", "island", "peace", "rhythm"),
new("Freddie Mercury", "Celebrities", "rock", "stage", "range"),
new("David Bowie", "Celebrities", "change", "glam", "space"),
new("Leonardo DiCaprio", "Celebrities", "cinema", "prize", "yacht"),
new("Brad Pitt", "Celebrities", "lead", "charm", "screen"),
new("Angelina Jolie", "Celebrities", "action", "charity", "screen"),
new("Tom Cruise", "Celebrities", "stunt", "run", "action"),
new("Tom Hanks", "Celebrities", "warm", "classic", "lead"),
new("Meryl Streep", "Celebrities", "acclaim", "accent", "prize"),
new("Denzel Washington", "Celebrities", "command", "drama", "lead"),
new("Morgan Freeman", "Celebrities", "voice", "calm", "wise"),
new("Robert De Niro", "Celebrities", "gritty", "classic", "crime"),
new("Al Pacino", "Celebrities", "intense", "crime", "loud"),
new("Clint Eastwood", "Celebrities", "western", "squint", "direct"),
new("Harrison Ford", "Celebrities", "hero", "hat", "classic"),
new("Arnold Schwarzenegger", "Celebrities", "muscle", "action", "office"),
new("Sylvester Stallone", "Celebrities", "grit", "punch", "action"),
new("Dwayne Johnson", "Celebrities", "muscle", "bald", "charm"),
new("Keanu Reeves", "Celebrities", "calm", "kind", "action"),
new("Johnny Depp", "Celebrities", "quirky", "costume", "screen"),
new("Robert Downey Jr", "Celebrities", "wit", "armor", "comeback"),
new("Scarlett Johansson", "Celebrities", "lead", "action", "voice"),
new("Jennifer Lawrence", "Celebrities", "candid", "bow", "screen"),
new("Emma Stone", "Celebrities", "bright", "prize", "screen"),
new("Margot Robbie", "Celebrities", "blonde", "bold", "screen"),
new("Ryan Reynolds", "Celebrities", "sarcasm", "wit", "brand"),
new("Ryan Gosling", "Celebrities", "cool", "quiet", "drive"),
new("Will Smith", "Celebrities", "charm", "action", "fresh"),
new("Samuel L Jackson", "Celebrities", "bold", "loud", "prolific"),
new("Jim Carrey", "Celebrities", "rubber", "wild", "comedy"),
new("Adam Sandler", "Celebrities", "casual", "comedy", "loud"),
new("Kevin Hart", "Celebrities", "short", "loud", "comedy"),
new("Eddie Murphy", "Celebrities", "laugh", "fast", "comedy"),
new("Steve Carell", "Celebrities", "awkward", "boss", "comedy"),
new("Jerry Seinfeld", "Celebrities", "observe", "sitcom", "standup"),
new("Chris Rock", "Celebrities", "sharp", "mic", "comedy"),
new("Dave Chappelle", "Celebrities", "sharp", "stage", "comedy"),
new("Oprah Winfrey", "Celebrities", "talk", "media", "books"),
new("Ellen DeGeneres", "Celebrities", "dance", "talk", "couch"),
new("Jimmy Fallon", "Celebrities", "games", "night", "laugh"),
new("Stephen Colbert", "Celebrities", "satire", "desk", "night"),
new("Conan O'Brien", "Celebrities", "tall", "red", "silly"),
new("David Letterman", "Celebrities", "gap", "desk", "beard"),
new("Kim Kardashian", "Celebrities", "media", "brand", "photo"),
new("Kylie Jenner", "Celebrities", "beauty", "youth", "social"),
new("Paris Hilton", "Celebrities", "heir", "pink", "party"),
new("Gordon Ramsay", "Celebrities", "yell", "kitchen", "sharp"),
new("Martha Stewart", "Celebrities", "home", "craft", "host"),
new("Snoop Dogg", "Celebrities", "relaxed", "rap", "brand"),
new("Elon Musk", "Celebrities", "rocket", "rich", "bold"),
new("Bill Gates", "Celebrities", "code", "charity", "glasses"),
new("Jeff Bezos", "Celebrities", "ship", "rich", "space"),
new("Mark Zuckerberg", "Celebrities", "social", "hoodie", "code"),
new("Steve Jobs", "Celebrities", "sleek", "stage", "vision"),
new("Michael Jordan", "Celebrities", "jump", "shoe", "ring"),
new("LeBron James", "Celebrities", "king", "court", "power"),
new("Kobe Bryant", "Celebrities", "drive", "fade", "ring"),
new("Shaquille O'Neal", "Celebrities", "giant", "laugh", "dunk"),
new("Serena Williams", "Celebrities", "serve", "power", "court"),
new("Roger Federer", "Celebrities", "grace", "court", "swiss"),
new("Lionel Messi", "Celebrities", "left", "small", "goal"),
new("Cristiano Ronaldo", "Celebrities", "jump", "brand", "goal"),
new("Usain Bolt", "Celebrities", "fast", "pose", "track"),
new("Tiger Woods", "Celebrities", "swing", "red", "green"),
new("Tom Brady", "Celebrities", "pass", "ring", "clutch"),
new("Wayne Gretzky", "Celebrities", "great", "ice", "pass"),
new("Airport", "Geography", "place", "destination", "world"),
new("Mountain", "Geography", "high", "rock", "climb"),
new("River", "Geography", "flow", "long", "water"),
new("Ocean", "Geography", "deep", "vast", "salt"),
new("Desert", "Geography", "dry", "sand", "heat"),
new("Forest", "Geography", "trees", "shade", "wild"),
new("Jungle", "Geography", "dense", "humid", "green"),
new("Island", "Geography", "alone", "shore", "water"),
new("Volcano", "Geography", "ash", "peak", "heat"),
new("Canyon", "Geography", "deep", "carved", "cliff"),
new("Waterfall", "Geography", "drop", "mist", "loud"),
new("Glacier", "Geography", "ice", "slow", "cold"),
new("Lake", "Geography", "calm", "shore", "fresh"),
new("Swamp", "Geography", "mud", "wet", "murky"),
new("Valley", "Geography", "low", "between", "green"),
new("Plateau", "Geography", "flat", "high", "table"),
new("Peninsula", "Geography", "stick", "coast", "three"),
new("Cave", "Geography", "dark", "echo", "hollow"),
new("Beach", "Geography", "sand", "wave", "sun"),
new("Cliff", "Geography", "steep", "edge", "drop"),
new("Prairie", "Geography", "flat", "grass", "wind"),
new("Tundra", "Geography", "cold", "flat", "bare"),
new("Reef", "Geography", "coral", "under", "bright"),
new("Fjord", "Geography", "narrow", "steep", "cold"),
new("Delta", "Geography", "mouth", "split", "silt"),
new("Archipelago", "Geography", "chain", "water", "group"),
new("Isthmus", "Geography", "narrow", "bridge", "link"),
new("Oasis", "Geography", "palm", "water", "dry"),
new("Geyser", "Geography", "steam", "burst", "hot"),
new("Dune", "Geography", "wind", "ridge", "sand"),
new("Paris", "Geography", "tower", "art", "romance"),
new("London", "Geography", "fog", "royal", "river"),
new("New York", "Geography", "tall", "busy", "grid"),
new("Tokyo", "Geography", "neon", "crowded", "order"),
new("Rome", "Geography", "ruins", "old", "hills"),
new("Cairo", "Geography", "dry", "ancient", "river"),
new("Sydney", "Geography", "harbor", "south", "shell"),
new("Rio", "Geography", "coast", "hill", "party"),
new("Moscow", "Geography", "cold", "dome", "square"),
new("Beijing", "Geography", "wall", "vast", "capital"),
new("Dubai", "Geography", "tall", "sand", "luxury"),
new("Venice", "Geography", "canal", "boat", "sink"),
new("Athens", "Geography", "marble", "old", "hill"),
new("Jerusalem", "Geography", "sacred", "wall", "old"),
new("Istanbul", "Geography", "bridge", "east", "west"),
new("Bangkok", "Geography", "warm", "street", "temple"),
new("Singapore", "Geography", "clean", "green", "port"),
new("Hong Kong", "Geography", "harbor", "dense", "sky"),
new("San Francisco", "Geography", "fog", "hill", "bridge"),
new("Los Angeles", "Geography", "sprawl", "sun", "film"),
new("Chicago", "Geography", "wind", "lake", "grid"),
new("Miami", "Geography", "warm", "palm", "coast"),
new("Las Vegas", "Geography", "lights", "dry", "risk"),
new("Toronto", "Geography", "tower", "lake", "north"),
new("Vancouver", "Geography", "rain", "peak", "coast"),
new("Mexico City", "Geography", "high", "vast", "basin"),
new("Buenos Aires", "Geography", "south", "dance", "wide"),
new("Cape Town", "Geography", "flat", "peak", "south"),
new("Nairobi", "Geography", "high", "park", "east"),
new("Mumbai", "Geography", "coast", "dense", "film"),
new("Delhi", "Geography", "old", "vast", "heat"),
new("Seoul", "Geography", "modern", "hill", "river"),
new("Berlin", "Geography", "wall", "art", "flat"),
new("Amsterdam", "Geography", "bike", "canal", "flat"),
new("Madrid", "Geography", "sun", "central", "plaza"),
new("Barcelona", "Geography", "coast", "curve", "art"),
new("Lisbon", "Geography", "hill", "tram", "coast"),
new("Dublin", "Geography", "green", "rain", "pub"),
new("Prague", "Geography", "spire", "bridge", "old"),
new("Vienna", "Geography", "music", "grand", "palace"),
new("Sahara", "Geography", "huge", "dry", "sand"),
new("Amazon", "Geography", "rain", "dense", "long"),
new("Nile", "Geography", "long", "north", "fertile"),
new("Himalayas", "Geography", "tall", "snow", "range"),
new("Andes", "Geography", "long", "spine", "high"),
new("Alps", "Geography", "snow", "peak", "ski"),
new("Rockies", "Geography", "ridge", "wild", "west"),
new("Everest", "Geography", "top", "thin", "cold"),
new("Antarctica", "Geography", "south", "ice", "empty"),
new("Arctic", "Geography", "north", "ice", "cold"),
new("Pacific", "Geography", "vast", "calm", "west"),
new("Atlantic", "Geography", "wide", "trade", "east"),
new("Mediterranean", "Geography", "warm", "basin", "old"),
new("Caribbean", "Geography", "warm", "clear", "island"),
new("Equator", "Geography", "line", "middle", "warm"),
new("Greenland", "Geography", "huge", "white", "north"),
new("Madagascar", "Geography", "split", "coast", "south"),
new("Hawaii", "Geography", "chain", "warm", "wave"),
new("Alaska", "Geography", "vast", "north", "cold"),
new("Iceland", "Geography", "fire", "ice", "north"),
new("Japan", "Geography", "island", "order", "east"),
new("Australia", "Geography", "dry", "south", "wide"),
new("Brazil", "Geography", "vast", "green", "south"),
new("Canada", "Geography", "north", "wide", "cold"),
new("Egypt", "Geography", "sand", "old", "river"),
new("Italy", "Geography", "boot", "old", "coast"),
new("France", "Geography", "west", "wine", "art"),
new("China", "Geography", "vast", "east", "old"),
new("India", "Geography", "south", "dense", "spice"),
new("Russia", "Geography", "huge", "cold", "east"),
new("Comet", "Astronomy", "space", "science", "night"),
new("Sun", "Astronomy", "bright", "heat", "center"),
new("Moon", "Astronomy", "night", "phase", "tide"),
new("Earth", "Astronomy", "home", "blue", "life"),
new("Mars", "Astronomy", "red", "dust", "neighbor"),
new("Venus", "Astronomy", "bright", "hot", "cloud"),
new("Mercury", "Astronomy", "small", "fast", "close"),
new("Jupiter", "Astronomy", "huge", "gas", "storm"),
new("Saturn", "Astronomy", "ring", "gold", "gas"),
new("Uranus", "Astronomy", "tilt", "blue", "cold"),
new("Neptune", "Astronomy", "far", "wind", "blue"),
new("Pluto", "Astronomy", "small", "ice", "far"),
new("Black Hole", "Astronomy", "dark", "pull", "deep"),
new("Supernova", "Astronomy", "burst", "bright", "end"),
new("Nebula", "Astronomy", "cloud", "dust", "glow"),
new("Galaxy", "Astronomy", "spiral", "vast", "group"),
new("Milky Way", "Astronomy", "band", "home", "night"),
new("Andromeda", "Astronomy", "near", "spiral", "far"),
new("Asteroid", "Astronomy", "rock", "float", "belt"),
new("Meteor", "Astronomy", "streak", "burn", "fast"),
new("Meteorite", "Astronomy", "rock", "land", "fall"),
new("Constellation", "Astronomy", "shape", "sky", "dots"),
new("Orion", "Astronomy", "belt", "hunter", "night"),
new("Big Dipper", "Astronomy", "spoon", "north", "guide"),
new("Polaris", "Astronomy", "north", "guide", "fixed"),
new("Sirius", "Astronomy", "bright", "dog", "night"),
new("Betelgeuse", "Astronomy", "red", "giant", "old"),
new("Vega", "Astronomy", "bright", "summer", "blue"),
new("Alpha Centauri", "Astronomy", "close", "triple", "far"),
new("Pulsar", "Astronomy", "spin", "pulse", "fast"),
new("Quasar", "Astronomy", "bright", "far", "beam"),
new("White Dwarf", "Astronomy", "small", "dense", "fade"),
new("Red Giant", "Astronomy", "swell", "old", "cool"),
new("Neutron Star", "Astronomy", "dense", "spin", "tiny"),
new("Eclipse", "Astronomy", "block", "shadow", "rare"),
new("Solstice", "Astronomy", "long", "short", "season"),
new("Equinox", "Astronomy", "equal", "day", "night"),
new("Orbit", "Astronomy", "path", "loop", "round"),
new("Gravity", "Astronomy", "pull", "hold", "force"),
new("Light Year", "Astronomy", "far", "measure", "time"),
new("Parsec", "Astronomy", "unit", "vast", "far"),
new("Aurora", "Astronomy", "glow", "pole", "curtain"),
new("Solar Flare", "Astronomy", "burst", "heat", "wave"),
new("Sunspot", "Astronomy", "dark", "patch", "cool"),
new("Corona", "Astronomy", "halo", "glow", "outer"),
new("Asteroid Belt", "Astronomy", "ring", "rock", "gap"),
new("Kuiper Belt", "Astronomy", "ice", "outer", "edge"),
new("Oort Cloud", "Astronomy", "shell", "far", "ice"),
new("Exoplanet", "Astronomy", "other", "far", "world"),
new("Europa", "Astronomy", "ice", "ocean", "moon"),
new("Titan", "Astronomy", "haze", "lake", "moon"),
new("Io", "Astronomy", "fire", "yellow", "moon"),
new("Ganymede", "Astronomy", "large", "moon", "ice"),
new("Phobos", "Astronomy", "small", "close", "red"),
new("Deimos", "Astronomy", "tiny", "red", "orbit"),
new("Ceres", "Astronomy", "dwarf", "belt", "round"),
new("Telescope", "Astronomy", "lens", "look", "zoom"),
new("Observatory", "Astronomy", "dome", "hill", "look"),
new("Hubble", "Astronomy", "eye", "orbit", "photo"),
new("Webb", "Astronomy", "gold", "heat", "deep"),
new("Voyager", "Astronomy", "far", "old", "record"),
new("Apollo", "Astronomy", "step", "flag", "trip"),
new("Rover", "Astronomy", "wheel", "red", "dig"),
new("Satellite", "Astronomy", "loop", "metal", "beam"),
new("Space Station", "Astronomy", "crew", "float", "lab"),
new("Astronaut", "Astronomy", "suit", "float", "crew"),
new("Cosmonaut", "Astronomy", "suit", "orbit", "crew"),
new("Rocket", "Astronomy", "blast", "tall", "rise"),
new("Shuttle", "Astronomy", "wing", "glide", "back"),
new("Launchpad", "Astronomy", "tower", "count", "fire"),
new("Crater", "Astronomy", "dent", "round", "hit"),
new("Vacuum", "Astronomy", "empty", "silent", "void"),
new("Dark Matter", "Astronomy", "hidden", "mass", "pull"),
new("Dark Energy", "Astronomy", "push", "grow", "void"),
new("Big Bang", "Astronomy", "start", "boom", "expand"),
new("Cosmos", "Astronomy", "all", "vast", "order"),
new("Universe", "Astronomy", "all", "vast", "space"),
new("Event Horizon", "Astronomy", "edge", "trap", "point"),
new("Singularity", "Astronomy", "point", "dense", "core"),
new("Redshift", "Astronomy", "stretch", "far", "away"),
new("Parallax", "Astronomy", "shift", "angle", "depth"),
new("Zenith", "Astronomy", "top", "above", "peak"),
new("Horizon", "Astronomy", "edge", "line", "view"),
new("Apogee", "Astronomy", "far", "peak", "loop"),
new("Perigee", "Astronomy", "close", "near", "loop"),
new("Full Moon", "Astronomy", "bright", "round", "night"),
new("New Moon", "Astronomy", "dark", "hide", "start"),
new("Crescent", "Astronomy", "thin", "curve", "slice"),
new("Blood Moon", "Astronomy", "red", "tint", "night"),
new("Blue Moon", "Astronomy", "rare", "twice", "month"),
new("Shooting Star", "Astronomy", "wish", "fast", "line"),
new("Northern Lights", "Astronomy", "green", "wave", "cold"),
new("Zodiac", "Astronomy", "band", "twelve", "sign"),
new("Astrology", "Astronomy", "sign", "chart", "fate"),
new("Binary Star", "Astronomy", "pair", "dance", "two"),
new("Star Cluster", "Astronomy", "crowd", "glow", "group"),
new("Cosmic Ray", "Astronomy", "beam", "fast", "hit"),
new("Space Junk", "Astronomy", "scrap", "drift", "risk"),
new("Terraform", "Astronomy", "change", "air", "life"),
new("Wormhole", "Astronomy", "short", "tunnel", "fold"),
new("Soccer", "Sports", "kick", "field", "goal"),
new("Basketball", "Sports", "hoop", "bounce", "court"),
new("Baseball", "Sports", "bat", "diamond", "catch"),
new("Football", "Sports", "yard", "tackle", "end"),
new("Tennis", "Sports", "net", "racket", "serve"),
new("Golf", "Sports", "club", "green", "quiet"),
new("Hockey", "Sports", "ice", "stick", "puck"),
new("Cricket", "Sports", "bat", "wickets", "long"),
new("Rugby", "Sports", "scrum", "oval", "tough"),
new("Volleyball", "Sports", "net", "spike", "sand"),
new("Boxing", "Sports", "ring", "glove", "round"),
new("Wrestling", "Sports", "mat", "pin", "grip"),
new("MMA", "Sports", "cage", "round", "mixed"),
new("Karate", "Sports", "belt", "kick", "bow"),
new("Judo", "Sports", "throw", "mat", "grip"),
new("Taekwondo", "Sports", "kick", "high", "belt"),
new("Fencing", "Sports", "blade", "mask", "lunge"),
new("Archery", "Sports", "bow", "aim", "quiet"),
new("Shooting", "Sports", "target", "steady", "aim"),
new("Swimming", "Sports", "lane", "lap", "pool"),
new("Diving", "Sports", "board", "flip", "splash"),
new("Water Polo", "Sports", "pool", "cap", "throw"),
new("Surfing", "Sports", "wave", "board", "balance"),
new("Rowing", "Sports", "oar", "sync", "boat"),
new("Kayaking", "Sports", "paddle", "narrow", "river"),
new("Sailing", "Sports", "wind", "mast", "deck"),
new("Skiing", "Sports", "snow", "slope", "pole"),
new("Snowboarding", "Sports", "edge", "snow", "carve"),
new("Figure Skating", "Sports", "spin", "ice", "grace"),
new("Speed Skating", "Sports", "lap", "blade", "fast"),
new("Curling", "Sports", "stone", "sweep", "ice"),
new("Bobsled", "Sports", "track", "ice", "fast"),
new("Biathlon", "Sports", "ski", "aim", "cold"),
new("Cycling", "Sports", "pedal", "pack", "road"),
new("Mountain Biking", "Sports", "dirt", "trail", "bump"),
new("BMX", "Sports", "jump", "small", "dirt"),
new("Triathlon", "Sports", "three", "long", "tough"),
new("Marathon", "Sports", "long", "pace", "road"),
new("Sprinting", "Sports", "fast", "lane", "burst"),
new("Hurdles", "Sports", "jump", "track", "pace"),
new("Long Jump", "Sports", "sand", "pit", "leap"),
new("High Jump", "Sports", "bar", "arch", "back"),
new("Pole Vault", "Sports", "bend", "high", "drop"),
new("Shot Put", "Sports", "heavy", "spin", "push"),
new("Javelin", "Sports", "spear", "run", "far"),
new("Discus", "Sports", "spin", "flat", "throw"),
new("Gymnastics", "Sports", "flip", "beam", "chalk"),
new("Weightlifting", "Sports", "bar", "heavy", "lift"),
new("Powerlifting", "Sports", "max", "iron", "strong"),
new("CrossFit", "Sports", "sweat", "timed", "intense"),
new("Badminton", "Sports", "fast", "net", "light"),
new("Table Tennis", "Sports", "spin", "small", "quick"),
new("Squash", "Sports", "wall", "box", "fast"),
new("Racquetball", "Sports", "wall", "bounce", "court"),
new("Pickleball", "Sports", "paddle", "court", "plastic"),
new("Handball", "Sports", "court", "throw", "fast"),
new("Lacrosse", "Sports", "net", "stick", "cradle"),
new("Field Hockey", "Sports", "turf", "stick", "curve"),
new("Softball", "Sports", "under", "base", "bat"),
new("Dodgeball", "Sports", "duck", "throw", "hit"),
new("Bowling", "Sports", "lane", "pin", "roll"),
new("Billiards", "Sports", "cue", "felt", "angle"),
new("Snooker", "Sports", "red", "table", "color"),
new("Darts", "Sports", "board", "aim", "pub"),
new("Horse Racing", "Sports", "track", "turf", "fast"),
new("Polo", "Sports", "mallet", "field", "horse"),
new("Rodeo", "Sports", "rope", "dust", "ride"),
new("Auto Racing", "Sports", "lap", "pit", "loud"),
new("NASCAR", "Sports", "oval", "draft", "pack"),
new("Rally", "Sports", "dirt", "drift", "stage"),
new("Motocross", "Sports", "jump", "mud", "bike"),
new("Skateboarding", "Sports", "deck", "rail", "trick"),
new("Parkour", "Sports", "vault", "wall", "flow"),
new("Climbing", "Sports", "grip", "chalk", "wall"),
new("Bouldering", "Sports", "mat", "low", "route"),
new("Ultimate Frisbee", "Sports", "disc", "field", "catch"),
new("Cheerleading", "Sports", "stunt", "crowd", "toss"),
new("Sumo", "Sports", "ring", "push", "heavy"),
new("Kickboxing", "Sports", "pad", "shin", "round"),
new("Muay Thai", "Sports", "elbow", "knee", "clinch"),
new("Jiu-Jitsu", "Sports", "ground", "tap", "choke"),
new("Cross Country", "Sports", "trail", "pace", "hills"),
new("Decathlon", "Sports", "ten", "all", "track"),
new("Skeleton", "Sports", "head", "ice", "slide"),
new("Luge", "Sports", "feet", "ice", "slide"),
new("Rhythmic", "Sports", "ribbon", "hoop", "grace"),
new("Synchronized", "Sports", "pool", "team", "hold"),
new("Bocce", "Sports", "roll", "grass", "close"),
new("Croquet", "Sports", "hoop", "lawn", "mallet"),
new("Shuffleboard", "Sports", "push", "deck", "slide"),
new("Horseshoes", "Sports", "iron", "pit", "toss"),
new("Cornhole", "Sports", "bag", "board", "toss"),
new("Arm Wrestling", "Sports", "elbow", "table", "grip"),
new("Tug of War", "Sports", "rope", "pull", "team"),
new("Canoeing", "Sports", "calm", "open", "paddle"),
new("Paddleboarding", "Sports", "stand", "calm", "board"),
new("Kitesurfing", "Sports", "wind", "pull", "jump"),
new("Windsurfing", "Sports", "sail", "lean", "wave"),
new("Paragliding", "Sports", "wing", "hill", "float"),
new("Skydiving", "Sports", "drop", "free", "chute"),
new("Guitar", "Music", "string", "strum", "neck"),
new("Piano", "Music", "keys", "black", "white"),
new("Drums", "Music", "beat", "stick", "loud"),
new("Violin", "Music", "bow", "chin", "classic"),
new("Cello", "Music", "deep", "bow", "sit"),
new("Bass", "Music", "low", "groove", "thick"),
new("Flute", "Music", "breath", "side", "light"),
new("Clarinet", "Music", "reed", "wood", "dark"),
new("Saxophone", "Music", "brass", "smooth", "reed"),
new("Trumpet", "Music", "horn", "valve", "bright"),
new("Trombone", "Music", "slide", "brass", "low"),
new("Tuba", "Music", "huge", "deep", "brass"),
new("Harp", "Music", "pluck", "tall", "angel"),
new("Banjo", "Music", "twang", "round", "folk"),
new("Ukulele", "Music", "small", "four", "island"),
new("Accordion", "Music", "fold", "push", "keys"),
new("Harmonica", "Music", "pocket", "blow", "blues"),
new("Bagpipes", "Music", "drone", "loud", "air"),
new("Tambourine", "Music", "shake", "ring", "hand"),
new("Xylophone", "Music", "bars", "mallet", "wood"),
new("Organ", "Music", "pipe", "grand", "hall"),
new("Synthesizer", "Music", "wire", "knob", "wave"),
new("Turntable", "Music", "spin", "needle", "mix"),
new("Microphone", "Music", "voice", "hold", "stage"),
new("Amplifier", "Music", "loud", "box", "plug"),
new("Headphones", "Music", "ears", "solo", "cord"),
new("Vinyl", "Music", "spin", "groove", "retro"),
new("Cassette", "Music", "tape", "flip", "retro"),
new("Album", "Music", "cover", "tracks", "full"),
new("Single", "Music", "one", "hit", "radio"),
new("Chorus", "Music", "repeat", "hook", "loud"),
new("Verse", "Music", "story", "part", "build"),
new("Bridge", "Music", "shift", "middle", "link"),
new("Solo", "Music", "alone", "spot", "show"),
new("Duet", "Music", "pair", "two", "blend"),
new("Choir", "Music", "group", "voice", "robe"),
new("Orchestra", "Music", "pit", "many", "grand"),
new("Symphony", "Music", "long", "grand", "part"),
new("Opera", "Music", "stage", "drama", "high"),
new("Ballet", "Music", "dance", "grace", "stage"),
new("Concert", "Music", "crowd", "live", "stage"),
new("Festival", "Music", "field", "days", "loud"),
new("Tour", "Music", "bus", "road", "stops"),
new("Encore", "Music", "back", "clap", "more"),
new("Backstage", "Music", "pass", "wait", "behind"),
new("Studio", "Music", "glass", "booth", "track"),
new("Producer", "Music", "mix", "board", "guide"),
new("Conductor", "Music", "stick", "wave", "front"),
new("Composer", "Music", "page", "write", "score"),
new("Lyrics", "Music", "words", "rhyme", "page"),
new("Melody", "Music", "tune", "hum", "main"),
new("Harmony", "Music", "blend", "chords", "rich"),
new("Rhythm", "Music", "pulse", "move", "time"),
new("Tempo", "Music", "fast", "slow", "pace"),
new("Pitch", "Music", "high", "low", "note"),
new("Chord", "Music", "stack", "three", "full"),
new("Scale", "Music", "climb", "step", "run"),
new("Octave", "Music", "eight", "same", "jump"),
new("Sharp", "Music", "up", "half", "high"),
new("Flat", "Music", "down", "half", "low"),
new("Metronome", "Music", "tick", "steady", "pace"),
new("Rock", "Music", "loud", "edge", "band"),
new("Pop", "Music", "catchy", "radio", "bright"),
new("Jazz", "Music", "swing", "loose", "night"),
new("Blues", "Music", "sad", "soul", "slow"),
new("Hip Hop", "Music", "beat", "flow", "rhyme"),
new("Country", "Music", "road", "twang", "truck"),
new("Classical", "Music", "old", "score", "hall"),
new("Reggae", "Music", "island", "chill", "off"),
new("Metal", "Music", "heavy", "fast", "dark"),
new("Punk", "Music", "fast", "loud", "raw"),
new("Folk", "Music", "story", "wood", "old"),
new("Soul", "Music", "deep", "feel", "warm"),
new("Funk", "Music", "groove", "bass", "move"),
new("Disco", "Music", "ball", "shine", "dance"),
new("Techno", "Music", "pulse", "club", "dark"),
new("House", "Music", "four", "dance", "loop"),
new("Dubstep", "Music", "drop", "heavy", "wobble"),
new("Ambient", "Music", "soft", "drift", "calm"),
new("Gospel", "Music", "clap", "raise", "faith"),
new("Salsa", "Music", "horn", "heat", "spin"),
new("Tango", "Music", "sharp", "pair", "mood"),
new("Bossa Nova", "Music", "soft", "sway", "coast"),
new("Karaoke", "Music", "screen", "mic", "fun"),
new("Acapella", "Music", "voice", "only", "blend"),
new("Acoustic", "Music", "wood", "bare", "soft"),
new("Ballad", "Music", "slow", "heart", "sad"),
new("Anthem", "Music", "crowd", "proud", "rise"),
new("Lullaby", "Music", "soft", "night", "sleep"),
new("Jingle", "Music", "short", "brand", "stuck"),
new("Soundtrack", "Music", "film", "mood", "scene"),
new("Remix", "Music", "flip", "new", "spin"),
new("Mashup", "Music", "blend", "two", "swap"),
new("Sample", "Music", "clip", "loop", "old"),
new("Beatbox", "Music", "mouth", "pulse", "solo"),
new("Whistle", "Music", "air", "lip", "tune"),
new("Hum", "Music", "soft", "close", "low"),
new("Vinyl", "Music", "black", "disk", "spin"),
new("Crescendo", "Music", "grow", "loud", "build"),
new("Fade Out", "Music", "soft", "end", "drift"),
new("Pyramids", "History", "stone", "sand", "tomb"),
new("Colosseum", "History", "arch", "crowd", "arena"),
new("Great Wall", "History", "long", "guard", "stone"),
new("Parthenon", "History", "pillar", "hill", "ruin"),
new("Stonehenge", "History", "ring", "stone", "old"),
new("Taj Mahal", "History", "white", "dome", "love"),
new("Machu Picchu", "History", "peak", "mist", "stone"),
new("Pompeii", "History", "ash", "frozen", "town"),
new("Sphinx", "History", "sand", "riddle", "face"),
new("Acropolis", "History", "high", "city", "old"),
new("Renaissance", "History", "art", "rebirth", "old"),
new("Industrial Revolution", "History", "steam", "coal", "mill"),
new("Cold War", "History", "ice", "tense", "spy"),
new("Space Race", "History", "moon", "rival", "fast"),
new("Gold Rush", "History", "west", "pan", "rich"),
new("Great Depression", "History", "crash", "poor", "line"),
new("Prohibition", "History", "ban", "secret", "bar"),
new("Roaring Twenties", "History", "jazz", "boom", "wild"),
new("Dark Ages", "History", "old", "slow", "castles"),
new("Viking Age", "History", "ship", "raid", "north"),
new("Silk Road", "History", "trade", "long", "cloth"),
new("Black Death", "History", "sick", "dark", "spread"),
new("Crusades", "History", "march", "sword", "faith"),
new("Feudalism", "History", "lord", "land", "serf"),
new("Enlightenment", "History", "reason", "book", "light"),
new("French Revolution", "History", "blade", "bread", "crown"),
new("American Revolution", "History", "tea", "tax", "free"),
new("Civil War", "History", "split", "blue", "gray"),
new("World War One", "History", "trench", "mud", "old"),
new("World War Two", "History", "global", "tank", "air"),
new("Berlin Wall", "History", "split", "concrete", "fall"),
new("Iron Curtain", "History", "border", "east", "west"),
new("Titanic", "History", "ice", "sink", "ship"),
new("Hindenburg", "History", "air", "fire", "blimp"),
new("Moon Landing", "History", "step", "dust", "flag"),
new("Printing Press", "History", "ink", "page", "copy"),
new("Compass", "History", "north", "guide", "ship"),
new("Gunpowder", "History", "boom", "dust", "spark"),
new("Steam Engine", "History", "rail", "coal", "move"),
new("Telegraph", "History", "wire", "tap", "code"),
new("Telephone", "History", "ring", "wire", "talk"),
new("Wright Brothers", "History", "wing", "sand", "fly"),
new("Roman Empire", "History", "road", "toga", "vast"),
new("Greek Empire", "History", "myth", "thought", "sea"),
new("Ottoman Empire", "History", "dome", "bridge", "east"),
new("British Empire", "History", "sun", "ship", "crown"),
new("Mongol Empire", "History", "horse", "steppe", "fast"),
new("Aztec Empire", "History", "sun", "lake", "gold"),
new("Inca Empire", "History", "peak", "road", "gold"),
new("Mayan", "History", "chart", "time", "jungle"),
new("Samurai", "History", "blade", "honor", "armor"),
new("Ninja", "History", "shadow", "stealth", "night"),
new("Knight", "History", "steel", "horse", "oath"),
new("Gladiator", "History", "sand", "fight", "crowd"),
new("Pharaoh", "History", "crown", "sand", "god"),
new("Emperor", "History", "throne", "vast", "rule"),
new("Caesar", "History", "blade", "back", "march"),
new("Cleopatra", "History", "queen", "river", "charm"),
new("Alexander", "History", "great", "young", "march"),
new("Napoleon", "History", "short", "march", "exile"),
new("Joan of Arc", "History", "young", "fire", "banner"),
new("Queen Victoria", "History", "crown", "long", "strict"),
new("Winston Churchill", "History", "smoke", "voice", "iron"),
new("Abraham Lincoln", "History", "tall", "hat", "split"),
new("George Washington", "History", "first", "river", "general"),
new("Thomas Jefferson", "History", "quill", "draft", "home"),
new("Benjamin Franklin", "History", "kite", "spark", "wise"),
new("Martin Luther King", "History", "dream", "march", "peace"),
new("Rosa Parks", "History", "seat", "bus", "stay"),
new("Nelson Mandela", "History", "cell", "free", "peace"),
new("Mahatma Gandhi", "History", "salt", "march", "calm"),
new("Mother Teresa", "History", "aid", "poor", "saint"),
new("Leonardo da Vinci", "History", "paint", "sketch", "mind"),
new("Michelangelo", "History", "chisel", "stone", "roof"),
new("Galileo", "History", "lens", "trial", "sky"),
new("Isaac Newton", "History", "fall", "force", "math"),
new("Albert Einstein", "History", "hair", "time", "mind"),
new("Marie Curie", "History", "glow", "lab", "prize"),
new("Charles Darwin", "History", "ship", "bird", "change"),
new("Christopher Columbus", "History", "sail", "west", "new"),
new("Ferdinand Magellan", "History", "round", "ship", "vast"),
new("Marco Polo", "History", "east", "tale", "trade"),
new("Amelia Earhart", "History", "fly", "lost", "solo"),
new("Neil Armstrong", "History", "first", "step", "boot"),
new("Socrates", "History", "ask", "cup", "wise"),
new("Plato", "History", "cave", "think", "book"),
new("Aristotle", "History", "logic", "teach", "mind"),
new("Confucius", "History", "order", "teach", "east"),
new("Sun Tzu", "History", "plan", "art", "book"),
new("Genghis Khan", "History", "horse", "bow", "east"),
new("Attila", "History", "raid", "west", "fear"),
new("Hannibal", "History", "peak", "march", "tusk"),
new("Spartacus", "History", "slave", "rebel", "blade"),
new("Henry VIII", "History", "six", "crown", "split"),
new("Catherine the Great", "History", "north", "throne", "grand"),
new("Marie Antoinette", "History", "cake", "court", "fall"),
new("Nikola Tesla", "History", "coil", "spark", "ac"),
new("Thomas Edison", "History", "bulb", "lab", "patent"),
new("Gutenberg", "History", "type", "metal", "book"),
new("Tutankhamun", "History", "gold", "mask", "young"),
new("Kiss", "Sex", "soft", "close", "warm"),
new("Hug", "Sex", "hold", "tight", "warm"),
new("Cuddle", "Sex", "cozy", "bed", "close"),
new("Flirt", "Sex", "wink", "play", "tease"),
new("Date", "Sex", "night", "out", "meet"),
new("Crush", "Sex", "blush", "sweet", "new"),
new("Love", "Sex", "deep", "bond", "heart"),
new("Lust", "Sex", "heat", "pull", "want"),
new("Desire", "Sex", "crave", "pull", "feel"),
new("Passion", "Sex", "fire", "intense", "rush"),
new("Romance", "Sex", "candle", "mood", "soft"),
new("Intimacy", "Sex", "close", "trust", "deep"),
new("Foreplay", "Sex", "build", "slow", "tease"),
new("Tease", "Sex", "play", "hint", "wait"),
new("Seduce", "Sex", "lure", "charm", "slow"),
new("Attraction", "Sex", "pull", "spark", "look"),
new("Chemistry", "Sex", "spark", "click", "flow"),
new("Affair", "Sex", "secret", "hide", "risk"),
new("Fling", "Sex", "brief", "fun", "fast"),
new("Hookup", "Sex", "casual", "night", "brief"),
new("One Night Stand", "Sex", "once", "morning", "brief"),
new("Friends with Benefits", "Sex", "casual", "rule", "mix"),
new("Polyamory", "Sex", "open", "many", "trust"),
new("Monogamy", "Sex", "one", "loyal", "pair"),
new("Swinger", "Sex", "swap", "party", "open"),
new("Threesome", "Sex", "three", "crowd", "bed"),
new("Orgy", "Sex", "group", "many", "wild"),
new("Fetish", "Sex", "niche", "fix", "spark"),
new("Kink", "Sex", "twist", "wild", "taboo"),
new("BDSM", "Sex", "role", "tie", "rule"),
new("Bondage", "Sex", "tie", "stay", "rope"),
new("Handcuffs", "Sex", "metal", "lock", "wrist"),
new("Blindfold", "Sex", "dark", "trust", "sight"),
new("Whip", "Sex", "snap", "leather", "sting"),
new("Spank", "Sex", "slap", "sting", "red"),
new("Roleplay", "Sex", "act", "scene", "pretend"),
new("Dominant", "Sex", "lead", "firm", "top"),
new("Submissive", "Sex", "yield", "soft", "follow"),
new("Safe Word", "Sex", "stop", "trust", "rule"),
new("Lingerie", "Sex", "lace", "sheer", "soft"),
new("Corset", "Sex", "tight", "lace", "waist"),
new("Stockings", "Sex", "sheer", "thigh", "long"),
new("Leather", "Sex", "sleek", "dark", "firm"),
new("Silk", "Sex", "smooth", "soft", "slide"),
new("Satin", "Sex", "shine", "slip", "bed"),
new("Condom", "Sex", "guard", "thin", "safe"),
new("Lube", "Sex", "slick", "glide", "bottle"),
new("Vibrator", "Sex", "buzz", "charge", "toy"),
new("Dildo", "Sex", "toy", "shape", "solo"),
new("Toy", "Sex", "fun", "play", "buzz"),
new("Massage", "Sex", "hands", "oil", "knead"),
new("Oil", "Sex", "slick", "warm", "shine"),
new("Candle", "Sex", "glow", "wax", "mood"),
new("Jacuzzi", "Sex", "warm", "bubble", "wet"),
new("Shower", "Sex", "steam", "wet", "slip"),
new("Bedroom", "Sex", "bed", "door", "lamp"),
new("Bed", "Sex", "soft", "sheet", "bounce"),
new("Couch", "Sex", "living", "cushion", "close"),
new("Backseat", "Sex", "tight", "car", "fog"),
new("Hotel", "Sex", "away", "key", "fresh"),
new("Honeymoon", "Sex", "trip", "pair", "new"),
new("Skinny Dipping", "Sex", "bare", "water", "night"),
new("Strip Poker", "Sex", "card", "lose", "layer"),
new("Stripper", "Sex", "pole", "stage", "tip"),
new("Lap Dance", "Sex", "close", "music", "chair"),
new("Pole", "Sex", "spin", "metal", "climb"),
new("Nude", "Sex", "bare", "raw", "skin"),
new("Topless", "Sex", "bare", "sun", "beach"),
new("Undress", "Sex", "off", "peel", "slow"),
new("Hickey", "Sex", "mark", "neck", "red"),
new("Bite", "Sex", "teeth", "soft", "mark"),
new("Scratch", "Sex", "nail", "back", "line"),
new("Moan", "Sex", "sound", "soft", "breath"),
new("Whisper", "Sex", "ear", "low", "soft"),
new("Sweat", "Sex", "heat", "damp", "work"),
new("Heartbeat", "Sex", "fast", "chest", "rush"),
new("Orgasm", "Sex", "peak", "rush", "end"),
new("Climax", "Sex", "top", "release", "wave"),
new("Quickie", "Sex", "fast", "rush", "brief"),
new("Afterglow", "Sex", "calm", "warm", "still"),
new("Pillow Talk", "Sex", "chat", "bed", "soft"),
new("Sexting", "Sex", "text", "phone", "flirt"),
new("Nudes", "Sex", "pic", "send", "bare"),
new("Booty Call", "Sex", "late", "text", "come"),
new("Dry Hump", "Sex", "clothes", "rub", "tease"),
new("Make Out", "Sex", "long", "close", "lips"),
new("French Kiss", "Sex", "deep", "warm", "close"),
new("Necking", "Sex", "soft", "touch", "close"),
new("Oral", "Sex", "mouth", "close", "give"),
new("Missionary", "Sex", "face", "close", "classic"),
new("Doggy Style", "Sex", "back", "knees", "angle"),
new("Cowgirl", "Sex", "top", "ride", "lead"),
new("Spoon", "Sex", "side", "fit", "close"),
new("Sixty Nine", "Sex", "flip", "pair", "both"),
new("Edging", "Sex", "wait", "hold", "build"),
new("Fantasy", "Sex", "mind", "dream", "wild"),
new("Taboo", "Sex", "rule", "break", "hide"),
new("Consent", "Sex", "yes", "ask", "safe"),
new("Virgin", "Sex", "first", "new", "pure"),
new("Libido", "Sex", "drive", "mood", "urge"),
new("Smartphone", "Technology", "pocket", "touch", "screen"),
new("Laptop", "Technology", "fold", "desk", "carry"),
new("Tablet", "Technology", "flat", "glass", "touch"),
new("Desktop", "Technology", "tower", "home", "fixed"),
new("Smartwatch", "Technology", "wrist", "step", "buzz"),
new("Earbuds", "Technology", "tiny", "case", "wire"),
new("Headset", "Technology", "ears", "mic", "chat"),
new("Keyboard", "Technology", "type", "click", "desk"),
new("Mouse", "Technology", "click", "move", "hand"),
new("Monitor", "Technology", "screen", "view", "desk"),
new("Printer", "Technology", "ink", "paper", "jam"),
new("Scanner", "Technology", "light", "copy", "flat"),
new("Router", "Technology", "blink", "box", "signal"),
new("Modem", "Technology", "wire", "box", "link"),
new("Cable", "Technology", "cord", "plug", "long"),
new("Charger", "Technology", "plug", "wall", "power"),
new("Battery", "Technology", "juice", "cell", "charge"),
new("Power Bank", "Technology", "brick", "carry", "juice"),
new("USB", "Technology", "small", "port", "stick"),
new("Hard Drive", "Technology", "spin", "store", "save"),
new("SSD", "Technology", "fast", "chip", "store"),
new("RAM", "Technology", "fast", "temp", "stick"),
new("CPU", "Technology", "brain", "chip", "heat"),
new("GPU", "Technology", "render", "fan", "frame"),
new("Motherboard", "Technology", "flat", "green", "hub"),
new("Camera", "Technology", "lens", "snap", "focus"),
new("Webcam", "Technology", "call", "top", "lens"),
new("Drone", "Technology", "fly", "buzz", "remote"),
new("Robot", "Technology", "metal", "move", "auto"),
new("AI", "Technology", "learn", "smart", "code"),
new("Algorithm", "Technology", "math", "rule", "sort"),
new("Software", "Technology", "code", "run", "app"),
new("Hardware", "Technology", "solid", "part", "build"),
new("App", "Technology", "icon", "tap", "open"),
new("Website", "Technology", "page", "link", "browse"),
new("Browser", "Technology", "tab", "search", "open"),
new("Search Engine", "Technology", "find", "list", "query"),
new("Email", "Technology", "inbox", "send", "spam"),
new("Password", "Technology", "lock", "hide", "key"),
new("Encryption", "Technology", "hide", "code", "safe"),
new("Firewall", "Technology", "block", "guard", "net"),
new("Virus", "Technology", "bad", "spread", "crash"),
new("Malware", "Technology", "sneak", "harm", "code"),
new("Hacker", "Technology", "break", "code", "mask"),
new("Cloud", "Technology", "store", "far", "sync"),
new("Server", "Technology", "rack", "cool", "host"),
new("Database", "Technology", "rows", "store", "list"),
new("Wi-Fi", "Technology", "air", "link", "signal"),
new("Bluetooth", "Technology", "short", "pair", "air"),
new("GPS", "Technology", "map", "route", "guide"),
new("QR Code", "Technology", "grid", "scan", "square"),
new("Barcode", "Technology", "line", "beep", "price"),
new("NFC", "Technology", "tap", "pay", "close"),
new("RFID", "Technology", "chip", "tag", "scan"),
new("VR", "Technology", "mask", "eyes", "world"),
new("AR", "Technology", "layer", "view", "lens"),
new("3D Printer", "Technology", "layer", "melt", "shape"),
new("Smart Home", "Technology", "voice", "auto", "room"),
new("Thermostat", "Technology", "wall", "heat", "dial"),
new("Doorbell", "Technology", "front", "cam", "ring"),
new("Streaming", "Technology", "live", "buffer", "watch"),
new("Podcast", "Technology", "talk", "ears", "show"),
new("Social Media", "Technology", "feed", "like", "post"),
new("Emoji", "Technology", "face", "tiny", "text"),
new("Meme", "Technology", "joke", "share", "pic"),
new("Hashtag", "Technology", "tag", "pound", "trend"),
new("Notification", "Technology", "buzz", "pop", "dot"),
new("Dark Mode", "Technology", "black", "eyes", "night"),
new("Pixel", "Technology", "dot", "tiny", "grid"),
new("Resolution", "Technology", "sharp", "size", "clear"),
new("FPS", "Technology", "smooth", "speed", "count"),
new("Lag", "Technology", "slow", "freeze", "wait"),
new("Glitch", "Technology", "bug", "weird", "jump"),
new("Bug", "Technology", "flaw", "fix", "code"),
new("Patch", "Technology", "fix", "update", "small"),
new("Update", "Technology", "new", "load", "wait"),
new("Download", "Technology", "pull", "save", "bar"),
new("Upload", "Technology", "push", "send", "bar"),
new("Backup", "Technology", "copy", "safe", "extra"),
new("Screenshot", "Technology", "snap", "view", "save"),
new("Touchscreen", "Technology", "tap", "swipe", "glass"),
new("Stylus", "Technology", "pen", "tip", "draw"),
new("Solar Panel", "Technology", "sun", "roof", "power"),
new("Electric Car", "Technology", "quiet", "plug", "charge"),
new("Autopilot", "Technology", "steer", "self", "road"),
new("Cryptocurrency", "Technology", "coin", "code", "chain"),
new("Blockchain", "Technology", "link", "block", "log"),
new("NFT", "Technology", "token", "own", "art"),
new("Quantum", "Technology", "tiny", "fast", "state"),
new("Satellite", "Technology", "orbit", "dish", "beam"),
new("Fiber Optic", "Technology", "glass", "light", "fast"),
new("Ethernet", "Technology", "port", "cord", "fast"),
new("HDMI", "Technology", "plug", "view", "sound"),
new("API", "Technology", "link", "talk", "code"),
new("Open Source", "Technology", "free", "share", "code"),
new("Beta", "Technology", "test", "early", "try"),
new("Console", "Technology", "box", "pad", "game"),
new("Controller", "Technology", "stick", "grip", "button"),
new("Microphone", "Technology", "talk", "pick", "sound"),
new("Speaker", "Technology", "loud", "cone", "sound")

    ];

    private readonly object _gate = new();
    private readonly List<Player> _players = [];
    private readonly GameWordCatalog _wordCatalog;
    private readonly HashSet<string> _usedWordNames = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _eliminatedTokens = new(StringComparer.Ordinal);
    private readonly HashSet<string> _voteRequests = new(StringComparer.Ordinal);
    private readonly HashSet<string> _wordSkipRequests = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _votes = new(StringComparer.Ordinal);
    private readonly List<string> _turnOrderTokens = [];
    private readonly HashSet<string> _turnsInCurrentPass = new(StringComparer.Ordinal);
    private readonly List<ClueEntry> _clueHistory = [];
    private int _roundNumber;
    private int _passesSinceLastVote;
    private string? _captainName;
    private string? _previousLiarToken;
    private string? _previousWord;
    private string? _firstPlayerToken;
    private string? _firstPlayerName;
    private string? _currentTurnToken;
    private string? _word;
    private string? _liarToken;
    private string? _liarHint;
    private VoteResult? _lastVoteResult;
    private int _wordVersion;
    private bool _roundInProgress;
    private bool _voteInProgress;
    private bool _playerVotingStarted;

    public GameService(GameWordCatalog wordCatalog)
    {
        _wordCatalog = wordCatalog;
    }

    internal static GameWord[] GetStarterWords() =>
        [.. StarterWords.Select(ValidateStarterWord)];

    public JoinResult Join(string name, string deviceId)
    {
        var cleanName = name.Trim();
        if (cleanName.Length is < 1 or > 24)
        {
            throw new GameRuleException("Name must be between 1 and 24 characters.");
        }

        if (!Guid.TryParseExact(deviceId, "N", out _))
        {
            throw new GameRuleException("Device session is invalid. Reload the page and try again.");
        }

        lock (_gate)
        {
            RemoveInactivePlayers();

            var existingPlayerIndex = _players.FindIndex(player =>
                string.Equals(player.DeviceId, deviceId, StringComparison.Ordinal));
            if (existingPlayerIndex >= 0)
            {
                var existingPlayer = _players[existingPlayerIndex] with { LastSeenAt = DateTimeOffset.UtcNow };
                _players[existingPlayerIndex] = existingPlayer;
                return new JoinResult(existingPlayer.Token, existingPlayer.Name);
            }

            if (_roundInProgress)
            {
                throw new GameRuleException("A round is in progress. Join after the captain ends it.");
            }

            if (_players.Any(player => string.Equals(player.Name, cleanName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new GameRuleException("That name is already in this game. Choose another.");
            }

            var token = Guid.NewGuid().ToString("N");
            _players.Add(new Player(token, cleanName, deviceId, DateTimeOffset.UtcNow));
            return new JoinResult(token, cleanName);
        }
    }

    public GameSnapshot GetSnapshot()
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            return CreateSnapshot();
        }
    }

    public void Heartbeat(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            var index = _players.IndexOf(player);
            _players[index] = player with { LastSeenAt = DateTimeOffset.UtcNow };
        }
    }

    public GameSnapshot Leave(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            if (_roundInProgress)
            {
                EndCurrentRound();
            }

            _players.Remove(player);
            return CreateSnapshot();
        }
    }

    public IReadOnlyList<WordCatalogEntry> GetWords()
        => _wordCatalog.GetWords();

    public GameWord AddWord(string word, string category, string hint) =>
        _wordCatalog.AddWord(word, category, hint);

    private static GameWord ValidateStarterWord(GameWord entry)
    {
        if (string.IsNullOrWhiteSpace(entry.ClueOne) ||
            string.IsNullOrWhiteSpace(entry.ClueTwo) ||
            string.IsNullOrWhiteSpace(entry.ClueThree) ||
            HintContainsWord(entry.Word, entry.ClueOne) ||
            HintContainsWord(entry.Word, entry.ClueTwo) ||
            HintContainsWord(entry.Word, entry.ClueThree))
        {
            throw new InvalidOperationException($"Starter clues for '{entry.Word}' must be nonempty and cannot contain the word.");
        }

        return entry;
    }

    private static bool HintContainsWord(string word, string hint)
    {
        var normalizedWord = Regex.Replace(word, @"[^\p{L}\p{N}]+", " ").Trim();
        var normalizedHint = Regex.Replace(hint, @"[^\p{L}\p{N}]+", " ").Trim();
        return hint.Contains(word, StringComparison.OrdinalIgnoreCase) ||
            normalizedHint.Contains(normalizedWord, StringComparison.OrdinalIgnoreCase);
    }

    private GameWord DrawNextWord()
    {
        var words = _wordCatalog.GetAllWords();
        var availableWords = words
            .Where(entry => !_usedWordNames.Contains(entry.Word))
            .ToArray();
        if (availableWords.Length == 0)
        {
            _usedWordNames.Clear();
            availableWords = words
                .Where(entry => !string.Equals(entry.Word, _previousWord, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (availableWords.Length == 0)
            {
                availableWords = words;
            }
        }

        var selectedWord = availableWords[Random.Shared.Next(availableWords.Length)];
        _usedWordNames.Add(selectedWord.Word);
        _previousWord = selectedWord.Word;
        return selectedWord;
    }

    public GameSnapshot StartRound(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            if (_roundInProgress)
            {
                throw new GameRuleException("Wait for the current round to finish before starting another.");
            }

            var captain = FindPlayer(token);
            if (_players.Count < 2)
            {
                throw new GameRuleException("At least two players must join before starting.");
            }

            var selectedWord = DrawNextWord();
            _word = selectedWord.Word;
            _liarHint = selectedWord.GetRandomClue();
            var possibleLiars = _players
                .Where(player => !string.Equals(player.Token, _previousLiarToken, StringComparison.Ordinal))
                .ToArray();
            _liarToken = possibleLiars[Random.Shared.Next(possibleLiars.Length)].Token;
            _previousLiarToken = _liarToken;
            _captainName = captain.Name;
            var firstPlayerIndex = Random.Shared.Next(_players.Count);
            var firstPlayer = _players[firstPlayerIndex];
            _firstPlayerToken = firstPlayer.Token;
            _firstPlayerName = firstPlayer.Name;
            _turnOrderTokens.Clear();
            for (var offset = 0; offset < _players.Count; offset++)
            {
                _turnOrderTokens.Add(_players[(firstPlayerIndex + offset) % _players.Count].Token);
            }

            _currentTurnToken = firstPlayer.Token;
            _turnsInCurrentPass.Clear();
            _clueHistory.Clear();
            _passesSinceLastVote = 0;
            _eliminatedTokens.Clear();
            _voteRequests.Clear();
            _wordSkipRequests.Clear();
            _votes.Clear();
            _lastVoteResult = null;
            _wordVersion = 0;
            _voteInProgress = false;
            _playerVotingStarted = false;
            _roundNumber++;
            _roundInProgress = true;
            if (GetEligiblePlayers().Length < 3)
            {
                CompleteLiarWin(null);
            }

            return CreateSnapshot();
        }
    }

    public PlayerAssignment GetAssignment(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (_voteInProgress)
            {
                throw new GameRuleException("Secrets are hidden while voting.");
            }

            if (_eliminatedTokens.Contains(token))
            {
                throw new GameRuleException("You were expelled from this round.");
            }

            var isLiar = string.Equals(token, _liarToken, StringComparison.Ordinal);
            var isFirstPlayer = string.Equals(token, _firstPlayerToken, StringComparison.Ordinal);
            return new PlayerAssignment(
                player.Name,
                isLiar,
                isLiar ? null : _word,
                _roundNumber,
                _captainName!,
                isFirstPlayer,
                isLiar && isFirstPlayer ? _liarHint : null);
        }
    }

    public GameSnapshot SubmitClue(string token, string clue)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (_voteInProgress)
            {
                throw new GameRuleException("Clues cannot be submitted while voting.");
            }

            if (!string.Equals(token, _currentTurnToken, StringComparison.Ordinal))
            {
                throw new GameRuleException("It is not your turn to submit a clue.");
            }

            var cleanClue = clue.Trim();
            if (cleanClue.Length is < 1 or > MaxClueLength)
            {
                throw new GameRuleException($"Clue must be between 1 and {MaxClueLength} characters.");
            }

            var secret = _word ?? throw new InvalidOperationException("The round has no secret word.");
            if (ContainsSecretFragment(secret, cleanClue))
            {
                throw new GameRuleException("Clue cannot include the secret word or a 3+ character fragment of it.");
            }

            _clueHistory.Add(new ClueEntry(_clueHistory.Count + 1, player.Name, cleanClue));
            _turnsInCurrentPass.Add(token);
            _wordSkipRequests.Clear();
            _currentTurnToken = FindNextEligibleToken(token);

            var eligibleTokens = GetEligiblePlayers().Select(eligiblePlayer => eligiblePlayer.Token).ToArray();
            if (eligibleTokens.All(_turnsInCurrentPass.Contains))
            {
                _passesSinceLastVote++;
                _turnsInCurrentPass.Clear();
                if (_passesSinceLastVote >= PassesBeforeAutomaticVote)
                {
                    StartPlayerVoting();
                }
            }

            return CreateSnapshot();
        }
    }

    public GameSnapshot RequestVote(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (_voteInProgress)
            {
                throw new GameRuleException("Voting is already in progress.");
            }

            var eligiblePlayers = GetEligiblePlayers();
            if (eligiblePlayers.Length < 2)
            {
                throw new GameRuleException("At least two active players are needed to vote.");
            }

            _voteRequests.Add(token);
            var majority = eligiblePlayers.Length / 2 + 1;
            if (_voteRequests.Count >= majority)
            {
                StartPlayerVoting();
            }

            return CreateSnapshot();
        }
    }

    public GameSnapshot RequestWordSkip(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (_playerVotingStarted)
            {
                throw new GameRuleException("The first player vote has already started.");
            }

            if (_clueHistory.Count > 0)
            {
                throw new GameRuleException("The word cannot be skipped after clue turns begin.");
            }

            var eligiblePlayers = GetEligiblePlayers();
            if (eligiblePlayers.Length < 2)
            {
                throw new GameRuleException("At least two active players are needed to vote on skipping the word.");
            }

            _wordSkipRequests.Add(token);
            var majority = eligiblePlayers.Length / 2 + 1;
            if (_wordSkipRequests.Count >= majority)
            {
                var selectedWord = DrawNextWord();
                _word = selectedWord.Word;
                _liarHint = selectedWord.GetRandomClue();
                _wordVersion++;
                _wordSkipRequests.Clear();
                _voteRequests.Clear();
            }

            return CreateSnapshot();
        }
    }

    public GameSnapshot CastVote(string token, string targetName)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var voter = FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (!_voteInProgress)
            {
                throw new GameRuleException("Voting has not started.");
            }

            if (_votes.ContainsKey(token))
            {
                throw new GameRuleException("You have already voted.");
            }

            var cleanTargetName = targetName.Trim();
            var target = _players.FirstOrDefault(player =>
                string.Equals(player.Name, cleanTargetName, StringComparison.OrdinalIgnoreCase));
            if (target is null || _eliminatedTokens.Contains(target.Token))
            {
                throw new GameRuleException("Choose a player who is still in this round.");
            }

            _votes.Add(voter.Token, target.Token);
            var eligiblePlayers = GetEligiblePlayers();
            if (_votes.Count < eligiblePlayers.Length)
            {
                return CreateSnapshot();
            }

            var voteCounts = _votes.Values
                .GroupBy(targetToken => targetToken, StringComparer.Ordinal)
                .Select(group => new { TargetToken = group.Key, Count = group.Count() })
                .ToArray();
            var highestVoteCount = voteCounts.Max(result => result.Count);
            var leadingTokens = voteCounts
                .Where(result => result.Count == highestVoteCount)
                .Select(result => result.TargetToken)
                .ToArray();

            _voteInProgress = false;
            _voteRequests.Clear();
            _votes.Clear();
            _passesSinceLastVote = 0;
            _turnsInCurrentPass.Clear();

            if (leadingTokens.Length > 1)
            {
                var tiedPlayerNames = leadingTokens
                    .Select(targetToken => FindPlayer(targetToken).Name)
                    .ToArray();
                _lastVoteResult = new VoteResult("tie", null, tiedPlayerNames, null, null);
                return CreateSnapshot();
            }

            var selectedPlayer = FindPlayer(leadingTokens[0]);
            if (string.Equals(selectedPlayer.Token, _liarToken, StringComparison.Ordinal))
            {
                var result = new VoteResult("liar-caught", selectedPlayer.Name, [], _word, selectedPlayer.Name);
                EndCurrentRound();
                _lastVoteResult = result;
                return CreateSnapshot();
            }

            _eliminatedTokens.Add(selectedPlayer.Token);
            if (string.Equals(selectedPlayer.Token, _currentTurnToken, StringComparison.Ordinal))
            {
                _currentTurnToken = FindNextEligibleToken(selectedPlayer.Token);
            }

            if (GetEligiblePlayers().Length < 3)
            {
                CompleteLiarWin(selectedPlayer.Name);
            }
            else
            {
                _lastVoteResult = new VoteResult("innocent-expelled", selectedPlayer.Name, [], null, null);
            }

            return CreateSnapshot();
        }
    }

    public GameSnapshot UndoVote(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var voter = FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (!_voteInProgress)
            {
                throw new GameRuleException("Voting has ended.");
            }

            if (!_votes.Remove(voter.Token))
            {
                throw new GameRuleException("You have not voted yet.");
            }

            return CreateSnapshot();
        }
    }

    public PlayerGameStatus GetPlayerStatus(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            return new PlayerGameStatus(
                _roundInProgress && _voteRequests.Contains(token),
                _roundInProgress && _votes.ContainsKey(token),
                _roundInProgress && _eliminatedTokens.Contains(token),
                _roundInProgress && _wordSkipRequests.Contains(token));
        }
    }

    private Player FindPlayer(string token) =>
        _players.FirstOrDefault(player => string.Equals(player.Token, token, StringComparison.Ordinal))
        ?? throw new GameRuleException("Player session not found. Join the game again.");

    private void EnsureEligibleVoter(string token)
    {
        if (_eliminatedTokens.Contains(token))
        {
            throw new GameRuleException("You were expelled from this round.");
        }
    }

    private Player[] GetEligiblePlayers() =>
        _players.Where(player => !_eliminatedTokens.Contains(player.Token)).ToArray();

    private void CompleteLiarWin(string? expelledPlayerName)
    {
        var liarToken = _liarToken ?? throw new InvalidOperationException("The round has no assigned liar.");
        var word = _word ?? throw new InvalidOperationException("The round has no secret word.");
        var liarName = FindPlayer(liarToken).Name;
        var result = new VoteResult("liar-wins", expelledPlayerName, [], word, liarName);
        EndCurrentRound();
        _lastVoteResult = result;
    }

    private void StartPlayerVoting()
    {
        _voteInProgress = true;
        _playerVotingStarted = true;
        _voteRequests.Clear();
        _wordSkipRequests.Clear();
        _votes.Clear();
        _lastVoteResult = null;
    }

    private string? FindNextEligibleToken(string token)
    {
        var currentIndex = _turnOrderTokens.FindIndex(turnToken =>
            string.Equals(turnToken, token, StringComparison.Ordinal));
        if (currentIndex < 0)
        {
            return GetEligiblePlayers().FirstOrDefault()?.Token;
        }

        for (var offset = 1; offset <= _turnOrderTokens.Count; offset++)
        {
            var candidate = _turnOrderTokens[(currentIndex + offset) % _turnOrderTokens.Count];
            if (!_eliminatedTokens.Contains(candidate) &&
                _players.Any(player => string.Equals(player.Token, candidate, StringComparison.Ordinal)))
            {
                return candidate;
            }
        }

        return null;
    }

    private static bool ContainsSecretFragment(string secret, string clue)
    {
        var clueWithoutPunctuation = Regex.Replace(clue, @"[^\p{L}\p{N}\s]+", string.Empty);
        var clueWords = Regex.Matches(clueWithoutPunctuation, @"[\p{L}\p{N}]+")
            .Select(match => match.Value)
            .ToArray();
        var secretWords = Regex.Matches(secret, @"[\p{L}\p{N}]+")
            .Select(match => match.Value)
            .ToArray();
        var combinedSecret = Regex.Replace(secret, @"[^\p{L}\p{N}]+", string.Empty);
        if (combinedSecret.Length >= 3 &&
            clueWords.Any(clueWord => clueWord.Contains(combinedSecret, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        foreach (var secretWord in secretWords)
        {
            if (secretWord.Length < 3)
            {
                if (clueWords.Any(clueWord =>
                        string.Equals(clueWord, secretWord, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }

                continue;
            }

            for (var fragmentLength = 3; fragmentLength <= secretWord.Length; fragmentLength++)
            {
                for (var start = 0; start <= secretWord.Length - fragmentLength; start++)
                {
                    var fragment = secretWord.Substring(start, fragmentLength);
                    if (clueWords.Any(clueWord =>
                            clueWord.Contains(fragment, StringComparison.OrdinalIgnoreCase)))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private void RemoveInactivePlayers()
    {
        var cutoff = DateTimeOffset.UtcNow - PlayerInactivityTimeout;
        var inactivePlayers = _players
            .Where(player => player.LastSeenAt < cutoff)
            .ToArray();

        if (inactivePlayers.Length == 0)
        {
            return;
        }

        if (_roundInProgress)
        {
            EndCurrentRound();
        }

        foreach (var player in inactivePlayers)
        {
            _players.Remove(player);
        }
    }

    private void EndCurrentRound()
    {
        _roundInProgress = false;
        _word = null;
        _liarToken = null;
        _liarHint = null;
        _captainName = null;
        _firstPlayerToken = null;
        _firstPlayerName = null;
        _currentTurnToken = null;
        _turnOrderTokens.Clear();
        _turnsInCurrentPass.Clear();
        _passesSinceLastVote = 0;
        _eliminatedTokens.Clear();
        _voteRequests.Clear();
        _wordSkipRequests.Clear();
        _votes.Clear();
        _wordVersion = 0;
        _voteInProgress = false;
        _playerVotingStarted = false;
        _lastVoteResult = null;
    }

    private GameSnapshot CreateSnapshot()
    {
        var eligiblePlayerCount = _roundInProgress ? GetEligiblePlayers().Length : 0;
        var voteRequestThreshold = eligiblePlayerCount == 0 ? 0 : eligiblePlayerCount / 2 + 1;
        var wordSkipRequestThreshold = eligiblePlayerCount == 0 ? 0 : eligiblePlayerCount / 2 + 1;
        var currentTurnPlayerName = _players.FirstOrDefault(player =>
            string.Equals(player.Token, _currentTurnToken, StringComparison.Ordinal))?.Name;
        var voteTallies = _voteInProgress
            ? GetEligiblePlayers()
                .Select(player => new VoteTally(
                    player.Name,
                    _votes.Values.Count(targetToken => string.Equals(targetToken, player.Token, StringComparison.Ordinal)),
                    _votes.ContainsKey(player.Token)))
                .ToArray()
            : [];
        return new GameSnapshot(
            _roundNumber,
            _roundInProgress,
            _captainName,
            _firstPlayerName,
            currentTurnPlayerName,
            _passesSinceLastVote,
            _clueHistory.ToArray(),
            _players.Select(player => player.Name).ToArray(),
            _wordCatalog.Count,
            _voteInProgress,
            _roundInProgress && !_playerVotingStarted && _clueHistory.Count == 0,
            _wordSkipRequests.Count,
            wordSkipRequestThreshold,
            _wordVersion,
            _voteRequests.Count,
            voteRequestThreshold,
            _votes.Count,
            voteTallies,
            _players
                .Where(player => _eliminatedTokens.Contains(player.Token))
                .Select(player => player.Name)
                .ToArray(),
            _lastVoteResult);
    }

    private sealed record Player(string Token, string Name, string DeviceId, DateTimeOffset LastSeenAt);
}

public sealed class GameRuleException(string message) : Exception(message);

public sealed record JoinResult(string Token, string Name);

public sealed record GameWord(string Word, string Category, string ClueOne, string ClueTwo, string ClueThree)
{
    public string GetRandomClue() =>
        Random.Shared.Next(3) switch
        {
            0 => ClueOne,
            1 => ClueTwo,
            _ => ClueThree
        };
}

public sealed record WordCatalogEntry(string Word, string Category);

public sealed record GameSnapshot(
    int RoundNumber,
    bool RoundInProgress,
    string? CaptainName,
    string? FirstPlayerName,
    string? CurrentTurnPlayerName,
    int PassesSinceLastVote,
    IReadOnlyList<ClueEntry> ClueHistory,
    IReadOnlyList<string> Players,
    int WordCount,
    bool VoteInProgress,
    bool CanVoteToSkipWord,
    int WordSkipRequestCount,
    int WordSkipRequestThreshold,
    int WordVersion,
    int VoteRequestCount,
    int VoteRequestThreshold,
    int VotesCastCount,
    IReadOnlyList<VoteTally> VoteTallies,
    IReadOnlyList<string> EliminatedPlayers,
    VoteResult? LastVoteResult);

public sealed record ClueEntry(int TurnNumber, string PlayerName, string Clue);

public sealed record VoteTally(string PlayerName, int VotesReceived, bool HasVoted);

public sealed record VoteResult(
    string Outcome,
    string? PlayerName,
    IReadOnlyList<string> TiedPlayerNames,
    string? Word,
    string? LiarName);

public sealed record PlayerGameStatus(
    bool HasRequestedVote,
    bool HasVoted,
    bool IsEliminated,
    bool HasRequestedWordSkip);

public sealed record PlayerAssignment(
    string PlayerName,
    bool IsLiar,
    string? Word,
    int RoundNumber,
    string CaptainName,
    bool IsFirstPlayer,
    string? Hint);
