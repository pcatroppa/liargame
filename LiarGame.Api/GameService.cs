namespace LiarGame.Api;

public sealed class GameService
{
    private static readonly TimeSpan PlayerInactivityTimeout = TimeSpan.FromMinutes(15);

    private static readonly GameWord[] StarterWords =
    [
        new("Airport", "Geography", "place"),
new("Lighthouse", "Geography", "place"),
new("Volcano", "Geography", "place"),
new("Waterfall", "Geography", "water"),
new("Mountain", "Geography", "landscape"),
new("River", "Geography", "water"),
new("Island", "Geography", "landscape"),
new("Desert", "Geography", "landscape"),
new("Coconut", "Food", "food"),
new("Ice cream", "Food", "food"),
new("Pancakes", "Food", "food"),
new("Yogurt", "Food", "food"),
new("Pizza", "Food", "dish"),
new("Sandwich", "Food", "dish"),
new("Pasta", "Food", "dish"),
new("Chocolate", "Food", "food"),
new("Dinosaur", "Animals", "animal"),
new("Jellyfish", "Animals", "animal"),
new("Kangaroo", "Animals", "animal"),
new("Octopus", "Animals", "animal"),
new("Elephant", "Animals", "animal"),
new("Penguin", "Animals", "animal"),
new("Turtle", "Animals", "animal"),
new("Dolphin", "Animals", "animal"),
new("Bicycle", "Things", "object"),
new("Campfire", "Things", "object"),
new("Elevator", "Things", "object"),
new("Guitar", "Things", "object"),
new("Hammock", "Things", "object"),
new("Notebook", "Things", "object"),
new("Sunglasses", "Things", "object"),
new("Umbrella", "Things", "object"),
new("Telescope", "Astronomy", "equipment"),
new("Moon", "Astronomy", "space"),
new("Planet", "Astronomy", "space"),
new("Star", "Astronomy", "space"),
new("Galaxy", "Astronomy", "space"),
new("Comet", "Astronomy", "space"),
new("Eclipse", "Astronomy", "space"),
new("Meteor", "Astronomy", "space"),
new("Fireworks", "Entertainment", "leisure"),
new("Mermaid", "Entertainment", "leisure"),
new("Movie", "Entertainment", "screen"),
new("Concert", "Entertainment", "performance"),
new("Board game", "Entertainment", "leisure"),
new("Circus", "Entertainment", "performance"),
new("Video game", "Entertainment", "leisure"),
new("Magic show", "Entertainment", "leisure"),
new("Piano", "Music", "instrument"),
new("Violin", "Music", "instrument"),
new("Cello", "Music", "performance"),
new("Harp", "Music", "instrument"),
new("Flute", "Music", "instrument"),
new("Clarinet", "Music", "performance"),
new("Saxophone", "Music", "instrument"),
new("Trumpet", "Music", "instrument"),
new("Trombone", "Music", "performance"),
new("Banjo", "Music", "instrument"),
new("Mandolin", "Music", "performance"),
new("Ukulele", "Music", "instrument"),
new("Drums", "Music", "instrument"),
new("Xylophone", "Music", "performance"),
new("Harmonica", "Music", "performance"),
new("Accordion", "Music", "performance"),
new("Synthesizer", "Music", "instrument"),
new("Microphone", "Music", "instrument"),
new("Amplifier", "Music", "instrument"),
new("Headphones", "Music", "instrument"),
new("Melody", "Music", "music"),
new("Harmony", "Music", "music"),
new("Rhythm", "Music", "music"),
new("Tempo", "Music", "performance"),
new("Chord", "Music", "performance"),
new("Chorus", "Music", "music"),
new("Verse", "Music", "music"),
new("Bridge", "Music", "performance"),
new("Opera", "Music", "style"),
new("Jazz", "Music", "style"),
new("Blues", "Music", "style"),
new("Rock", "Music", "style"),
new("Pop", "Music", "style"),
new("Hip-hop", "Music", "performance"),
new("Rap", "Music", "performance"),
new("Soul", "Music", "performance"),
new("Funk", "Music", "style"),
new("Disco", "Music", "style"),
new("Reggae", "Music", "style"),
new("Punk", "Music", "style"),
new("Metal", "Music", "style"),
new("Classical", "Music", "style"),
new("Country", "Music", "style"),
new("Folk", "Music", "performance"),
new("Gospel", "Music", "style"),
new("House", "Music", "performance"),
new("Techno", "Music", "style"),
new("Trance", "Music", "performance"),
new("Dubstep", "Music", "performance"),
new("Salsa", "Music", "style"),
new("Tango", "Music", "style"),
new("Flamenco", "Music", "performance"),
new("Samba", "Music", "performance"),
new("Orchestra", "Music", "music"),
new("Choir", "Music", "music"),
new("Conductor", "Music", "performance"),
new("Composer", "Music", "performance"),
new("Songwriter", "Music", "music"),
new("Producer", "Music", "performance"),
new("DJ", "Music", "performance"),
new("Album", "Music", "music"),
new("Playlist", "Music", "music"),
new("Festival", "Music", "music"),
new("Pyramid", "History", "the past"),
new("Colosseum", "History", "the past"),
new("Acropolis", "History", "the past"),
new("Stonehenge", "History", "the past"),
new("Pompeii", "History", "the past"),
new("Babylon", "History", "the past"),
new("Cleopatra", "History", "person"),
new("Pharaoh", "History", "the past"),
new("Caesar", "History", "person"),
new("Hannibal", "History", "the past"),
new("Alexander", "History", "the past"),
new("Aristotle", "History", "person"),
new("Socrates", "History", "person"),
new("Plato", "History", "person"),
new("Confucius", "History", "person"),
new("Genghis", "History", "person"),
new("Joan", "History", "person"),
new("Charlemagne", "History", "the past"),
new("Renaissance", "History", "the past"),
new("Reformation", "History", "the past"),
new("Enlightenment", "History", "the past"),
new("Revolution", "History", "event"),
new("Industrialization", "History", "the past"),
new("Suffrage", "History", "the past"),
new("Abolitionism", "History", "the past"),
new("Apartheid", "History", "the past"),
new("Empire", "History", "society"),
new("Dynasty", "History", "society"),
new("Crusade", "History", "event"),
new("Samurai", "History", "the past"),
new("Shogun", "History", "the past"),
new("Knight", "History", "the past"),
new("Castle", "History", "the past"),
new("Magna", "History", "the past"),
new("Carta", "History", "the past"),
new("Printing", "History", "the past"),
new("press", "History", "the past"),
new("Rosetta", "History", "the past"),
new("Stone", "History", "the past"),
new("Silk", "History", "the past"),
new("Road", "History", "the past"),
new("Viking", "History", "the past"),
new("Waterloo", "History", "the past"),
new("Normandy", "History", "the past"),
new("Pearl", "History", "the past"),
new("Harbor", "History", "the past"),
new("Apollo", "History", "the past"),
new("landing", "History", "event"),
new("Cold", "History", "the past"),
new("War", "History", "event"),
new("Berlin", "History", "the past"),
new("Wall", "History", "the past"),
new("Treaty", "History", "the past"),
new("Constitution", "History", "the past"),
new("Declaration", "History", "the past"),
new("Parliament", "History", "the past"),
new("Republic", "History", "society"),
new("Democracy", "History", "the past"),
new("Colony", "History", "the past"),
new("Expedition", "History", "event"),
new("Artifact", "History", "the past"),
new("Fossil", "History", "the past"),
new("Manuscript", "History", "the past"),
new("Hieroglyphics", "History", "the past"),
new("Attraction", "Sex", "intimacy"),
new("Romance", "Sex", "intimacy"),
new("Dating", "Sex", "relationships"),
new("Intimacy", "Sex", "intimacy"),
new("Consent", "Sex", "personal"),
new("Chemistry", "Sex", "intimacy"),
new("Flirting", "Sex", "intimacy"),
new("Passion", "Sex", "intimacy"),
new("Desire", "Sex", "intimacy"),
new("Affection", "Sex", "intimacy"),
new("Kissing", "Sex", "intimacy"),
new("Cuddling", "Sex", "intimacy"),
new("Foreplay", "Sex", "intimacy"),
new("Boundaries", "Sex", "personal"),
new("Communication", "Sex", "personal"),
new("Trust", "Sex", "intimacy"),
new("Compatibility", "Sex", "intimacy"),
new("Monogamy", "Sex", "intimacy"),
new("Polyamory", "Sex", "intimacy"),
new("Marriage", "Sex", "relationships"),
new("Partnership", "Sex", "relationships"),
new("Commitment", "Sex", "intimacy"),
new("Anniversary", "Sex", "intimacy"),
new("Honeymoon", "Sex", "relationships"),
new("Courtship", "Sex", "intimacy"),
new("Crush", "Sex", "intimacy"),
new("Soulmate", "Sex", "intimacy"),
new("Fertility", "Sex", "intimacy"),
new("Reproduction", "Sex", "intimacy"),
new("Contraception", "Sex", "health"),
new("Condom", "Sex", "health"),
new("Menstruation", "Sex", "intimacy"),
new("Ovulation", "Sex", "intimacy"),
new("Pregnancy", "Sex", "intimacy"),
new("Parenthood", "Sex", "intimacy"),
new("Abstinence", "Sex", "intimacy"),
new("Celibacy", "Sex", "intimacy"),
new("Orientation", "Sex", "intimacy"),
new("Identity", "Sex", "intimacy"),
new("Expression", "Sex", "intimacy"),
new("Relationship", "Sex", "relationships"),
new("Breakup", "Sex", "relationships"),
new("Reconciliation", "Sex", "intimacy"),
new("Proposal", "Sex", "intimacy"),
new("Engagement", "Sex", "intimacy"),
new("Wedding", "Sex", "relationships"),
new("Vows", "Sex", "intimacy"),
new("Divorce", "Sex", "intimacy"),
new("Counseling", "Sex", "intimacy"),
new("Privacy", "Sex", "personal"),
new("Respect", "Sex", "personal"),
new("Safe", "Sex", "intimacy"),
new("sex", "Sex", "intimacy"),
new("Sexual", "Sex", "intimacy"),
new("health", "Sex", "intimacy"),
new("Testing", "Sex", "health"),
new("Libido", "Sex", "intimacy"),
new("Arousal", "Sex", "intimacy"),
new("Pleasure", "Sex", "intimacy"),
new("Orgasm", "Sex", "intimacy"),
new("Computer", "Technology", "device"),
new("Laptop", "Technology", "device"),
new("Desktop", "Technology", "innovation"),
new("Tablet", "Technology", "device"),
new("Smartphone", "Technology", "device"),
new("Smartwatch", "Technology", "innovation"),
new("Server", "Technology", "device"),
new("Mainframe", "Technology", "innovation"),
new("Keyboard", "Technology", "device"),
new("Mouse", "Technology", "device"),
new("Monitor", "Technology", "device"),
new("Printer", "Technology", "device"),
new("Scanner", "Technology", "innovation"),
new("Webcam", "Technology", "innovation"),
new("Router", "Technology", "device"),
new("Modem", "Technology", "innovation"),
new("Firewall", "Technology", "security"),
new("Database", "Technology", "software"),
new("Internet", "Technology", "innovation"),
new("Website", "Technology", "software"),
new("Browser", "Technology", "software"),
new("Algorithm", "Technology", "software"),
new("Source", "Technology", "innovation"),
new("code", "Technology", "innovation"),
new("Repository", "Technology", "innovation"),
new("Compiler", "Technology", "software"),
new("Programming", "Technology", "software"),
new("API", "Technology", "software"),
new("Framework", "Technology", "software"),
new("Library", "Technology", "innovation"),
new("Container", "Technology", "innovation"),
new("Kubernetes", "Technology", "innovation"),
new("Docker", "Technology", "innovation"),
new("Microservice", "Technology", "innovation"),
new("Cloud", "Technology", "innovation"),
new("Artificial", "Technology", "innovation"),
new("intelligence", "Technology", "innovation"),
new("Machine", "Technology", "innovation"),
new("learning", "Technology", "innovation"),
new("Neural", "Technology", "innovation"),
new("network", "Technology", "innovation"),
new("Chatbot", "Technology", "innovation"),
new("Robotics", "Technology", "device"),
new("Automation", "Technology", "innovation"),
new("Sensor", "Technology", "innovation"),
new("Drone", "Technology", "device"),
new("Satellite", "Technology", "device"),
new("GPS", "Technology", "innovation"),
new("Bluetooth", "Technology", "innovation"),
new("Wi-Fi", "Technology", "innovation"),
new("Ethernet", "Technology", "innovation"),
new("5G", "Technology", "innovation"),
new("USB", "Technology", "innovation"),
new("Processor", "Technology", "device"),
new("GPU", "Technology", "innovation"),
new("CPU", "Technology", "innovation"),
new("Motherboard", "Technology", "innovation"),
new("Semiconductor", "Technology", "innovation"),
new("Microchip", "Technology", "device"),
new("Encryption", "Technology", "security"),
new("Password", "Technology", "security"),
new("Biometrics", "Technology", "security"),
new("Cybersecurity", "Technology", "security"),
new("Malware", "Technology", "security"),
new("Ransomware", "Technology", "innovation"),
new("Phishing", "Technology", "security"),
new("Blockchain", "Technology", "innovation"),
new("Cryptocurrency", "Technology", "innovation"),
new("Virtual", "Technology", "innovation"),
new("reality", "Technology", "innovation"),
new("Augmented", "Technology", "innovation"),
new("3D", "Technology", "innovation"),
new("Quantum", "Technology", "innovation"),
new("computing", "Technology", "innovation"),
new("Data", "Technology", "innovation"),
new("science", "Technology", "innovation"),
new("Analytics", "Technology", "innovation"),
new("Continent", "Geography", "place"),
new("Peninsula", "Geography", "landscape"),
new("Archipelago", "Geography", "place"),
new("Strait", "Geography", "place"),
new("Isthmus", "Geography", "place"),
new("Fjord", "Geography", "place"),
new("Glacier", "Geography", "landscape"),
new("Canyon", "Geography", "landscape"),
new("Gorge", "Geography", "place"),
new("Plateau", "Geography", "landscape"),
new("Valley", "Geography", "landscape"),
new("Basin", "Geography", "place"),
new("Prairie", "Geography", "place"),
new("Savanna", "Geography", "place"),
new("Rainforest", "Geography", "landscape"),
new("Jungle", "Geography", "place"),
new("Tundra", "Geography", "place"),
new("Wetland", "Geography", "place"),
new("Marsh", "Geography", "place"),
new("Swamp", "Geography", "place"),
new("Reef", "Geography", "water"),
new("Atoll", "Geography", "place"),
new("Lagoon", "Geography", "water"),
new("Bay", "Geography", "water"),
new("Gulf", "Geography", "water"),
new("Cape", "Geography", "place"),
new("Cliff", "Geography", "landscape"),
new("Coastline", "Geography", "place"),
new("Beach", "Geography", "place"),
new("Dune", "Geography", "place"),
new("Oasis", "Geography", "place"),
new("Mesa", "Geography", "place"),
new("Delta", "Geography", "water"),
new("Estuary", "Geography", "place"),
new("Tributary", "Geography", "place"),
new("Watershed", "Geography", "place"),
new("Rapids", "Geography", "place"),
new("Canal", "Geography", "water"),
new("Aqueduct", "Geography", "place"),
new("Reservoir", "Geography", "place"),
new("Dam", "Geography", "place"),
new("Lake", "Geography", "water"),
new("Pond", "Geography", "place"),
new("Spring", "Geography", "place"),
new("Geyser", "Geography", "place"),
new("Ocean", "Geography", "water"),
new("Equator", "Geography", "place"),
new("Latitude", "Geography", "place"),
new("Longitude", "Geography", "place"),
new("Hemisphere", "Geography", "place"),
new("Border", "Geography", "place"),
new("Frontier", "Geography", "place"),
new("Capital", "Geography", "place"),
new("Metropolis", "Geography", "place"),
new("Province", "Geography", "place"),
new("Territory", "Geography", "place"),
new("Nation", "Geography", "place"),
new("Region", "Geography", "place"),
new("County", "Geography", "place"),
new("District", "Geography", "place"),
new("Monsoon", "Geography", "place"),
new("Tornado", "Geography", "place"),
new("Hurricane", "Geography", "place"),
new("Typhoon", "Geography", "place"),
new("Cyclone", "Geography", "place"),
new("Earthquake", "Geography", "place"),
new("Tsunami", "Geography", "place"),
new("Landslide", "Geography", "place"),
new("Avalanche", "Geography", "place"),
new("Erosion", "Geography", "place"),
new("Apple", "Food", "ingredient"),
new("Banana", "Food", "ingredient"),
new("Orange", "Food", "ingredient"),
new("Mango", "Food", "ingredient"),
new("Pineapple", "Food", "ingredient"),
new("Papaya", "Food", "food"),
new("Guava", "Food", "food"),
new("Kiwi", "Food", "food"),
new("Pear", "Food", "ingredient"),
new("Peach", "Food", "ingredient"),
new("Plum", "Food", "ingredient"),
new("Cherry", "Food", "ingredient"),
new("Strawberry", "Food", "ingredient"),
new("Raspberry", "Food", "ingredient"),
new("Blueberry", "Food", "ingredient"),
new("Watermelon", "Food", "food"),
new("Cantaloupe", "Food", "food"),
new("Grapefruit", "Food", "food"),
new("Lemon", "Food", "ingredient"),
new("Lime", "Food", "ingredient"),
new("Avocado", "Food", "food"),
new("Tomato", "Food", "ingredient"),
new("Cucumber", "Food", "food"),
new("Carrot", "Food", "ingredient"),
new("Broccoli", "Food", "ingredient"),
new("Spinach", "Food", "food"),
new("Lettuce", "Food", "food"),
new("Kale", "Food", "food"),
new("Cabbage", "Food", "food"),
new("Potato", "Food", "ingredient"),
new("Onion", "Food", "ingredient"),
new("Garlic", "Food", "food"),
new("Ginger", "Food", "food"),
new("Mushroom", "Food", "food"),
new("Pepper", "Food", "food"),
new("Eggplant", "Food", "food"),
new("Zucchini", "Food", "food"),
new("Pumpkin", "Food", "food"),
new("Corn", "Food", "food"),
new("Peas", "Food", "food"),
new("Beans", "Food", "food"),
new("Lentils", "Food", "food"),
new("Chickpeas", "Food", "food"),
new("Rice", "Food", "food"),
new("Quinoa", "Food", "food"),
new("Oats", "Food", "food"),
new("Barley", "Food", "food"),
new("Wheat", "Food", "food"),
new("Bread", "Food", "food"),
new("Bagel", "Food", "food"),
new("Croissant", "Food", "food"),
new("Muffin", "Food", "food"),
new("Waffle", "Food", "food"),
new("Omelette", "Food", "food"),
new("Bacon", "Food", "food"),
new("Sausage", "Food", "food"),
new("Cereal", "Food", "food"),
new("Granola", "Food", "food"),
new("Cheese", "Food", "food"),
new("Milk", "Food", "food"),
new("Cream", "Food", "food"),
new("Butter", "Food", "food"),
new("Cheddar", "Food", "food"),
new("Mozzarella", "Food", "food"),
new("Parmesan", "Food", "food"),
new("Feta", "Food", "food"),
new("Soup", "Food", "dish"),
new("Stew", "Food", "dish"),
new("Chowder", "Food", "food"),
new("Chili", "Food", "food"),
new("Curry", "Food", "dish"),
new("Lasagna", "Food", "dish"),
new("Risotto", "Food", "food"),
new("Paella", "Food", "food"),
new("Sushi", "Food", "dish"),
new("Sashimi", "Food", "food"),
new("Ramen", "Food", "dish"),
new("Pho", "Food", "food"),
new("Dumplings", "Food", "food"),
new("Tacos", "Food", "dish"),
new("Burrito", "Food", "food"),
new("Nachos", "Food", "food"),
new("Hamburger", "Food", "dish"),
new("Steak", "Food", "food"),
new("Salmon", "Food", "food"),
new("Tuna", "Food", "food"),
new("Shrimp", "Food", "food"),
new("Crab", "Food", "food"),
new("Lobster", "Food", "food"),
new("Lion", "Animals", "animal"),
new("Tiger", "Animals", "animal"),
new("Leopard", "Animals", "animal"),
new("Cheetah", "Animals", "animal"),
new("Jaguar", "Animals", "animal"),
new("Panther", "Animals", "animal"),
new("Lynx", "Animals", "animal"),
new("Wolf", "Animals", "animal"),
new("Fox", "Animals", "animal"),
new("Coyote", "Animals", "animal"),
new("Hyena", "Animals", "animal"),
new("Bear", "Animals", "animal"),
new("Panda", "Animals", "animal"),
new("Koala", "Animals", "animal"),
new("Sloth", "Animals", "animal"),
new("Anteater", "Animals", "animal"),
new("Armadillo", "Animals", "animal"),
new("Hedgehog", "Animals", "animal"),
new("Porcupine", "Animals", "animal"),
new("Beaver", "Animals", "animal"),
new("Otter", "Animals", "animal"),
new("Badger", "Animals", "animal"),
new("Raccoon", "Animals", "animal"),
new("Squirrel", "Animals", "animal"),
new("Rabbit", "Animals", "animal"),
new("Deer", "Animals", "animal"),
new("Elk", "Animals", "animal"),
new("Moose", "Animals", "animal"),
new("Reindeer", "Animals", "animal"),
new("Antelope", "Animals", "animal"),
new("Giraffe", "Animals", "animal"),
new("Zebra", "Animals", "animal"),
new("Horse", "Animals", "animal"),
new("Donkey", "Animals", "animal"),
new("Camel", "Animals", "animal"),
new("Llama", "Animals", "animal"),
new("Alpaca", "Animals", "animal"),
new("Bison", "Animals", "animal"),
new("Yak", "Animals", "animal"),
new("Cow", "Animals", "animal"),
new("Goat", "Animals", "animal"),
new("Sheep", "Animals", "animal"),
new("Pig", "Animals", "animal"),
new("Boar", "Animals", "animal"),
new("Hippopotamus", "Animals", "animal"),
new("Rhinoceros", "Animals", "animal"),
new("Walrus", "Animals", "animal"),
new("Seal", "Animals", "animal"),
new("Manatee", "Animals", "animal"),
new("Whale", "Animals", "animal"),
new("Orca", "Animals", "animal"),
new("Narwhal", "Animals", "animal"),
new("Shark", "Animals", "animal"),
new("Eagle", "Animals", "animal"),
new("Hawk", "Animals", "animal"),
new("Falcon", "Animals", "animal"),
new("Owl", "Animals", "animal"),
new("Vulture", "Animals", "animal"),
new("Condor", "Animals", "animal"),
new("Parrot", "Animals", "animal"),
new("Macaw", "Animals", "animal"),
new("Toucan", "Animals", "animal"),
new("Flamingo", "Animals", "animal"),
new("Swan", "Animals", "animal"),
new("Goose", "Animals", "animal"),
new("Heron", "Animals", "animal"),
new("Pelican", "Animals", "animal"),
new("Puffin", "Animals", "animal"),
new("Ostrich", "Animals", "animal"),
new("Emu", "Animals", "animal"),
new("Peacock", "Animals", "animal"),
new("Frog", "Animals", "animal"),
new("Toad", "Animals", "animal"),
new("Salamander", "Animals", "animal"),
new("Axolotl", "Animals", "animal"),
new("Crocodile", "Animals", "animal"),
new("Alligator", "Animals", "animal"),
new("Iguana", "Animals", "animal"),
new("Gecko", "Animals", "animal"),
new("Chameleon", "Animals", "animal"),
new("Python", "Animals", "animal"),
new("Cobra", "Animals", "animal"),
new("Viper", "Animals", "animal"),
new("Butterfly", "Animals", "animal"),
new("Moth", "Animals", "animal"),
new("Bee", "Animals", "animal"),
new("Wasp", "Animals", "animal"),
new("Ant", "Animals", "animal"),
new("Beetle", "Animals", "animal"),
new("Dragonfly", "Animals", "animal"),
new("Scorpion", "Animals", "animal"),
new("Spider", "Animals", "animal"),
new("Tarantula", "Animals", "animal"),
new("Snail", "Animals", "animal"),
new("Starfish", "Animals", "animal"),
new("Squid", "Animals", "animal"),
new("Cuttlefish", "Animals", "animal"),
new("Backpack", "Things", "object"),
new("Suitcase", "Things", "object"),
new("Wallet", "Things", "object"),
new("Purse", "Things", "object"),
new("Keychain", "Things", "object"),
new("Watch", "Things", "object"),
new("Clock", "Things", "object"),
new("Mirror", "Things", "object"),
new("Comb", "Things", "object"),
new("Brush", "Things", "object"),
new("Toothbrush", "Things", "object"),
new("Soap", "Things", "object"),
new("Shampoo", "Things", "object"),
new("Towel", "Things", "object"),
new("Blanket", "Things", "object"),
new("Pillow", "Things", "object"),
new("Mattress", "Things", "furniture"),
new("Sofa", "Things", "furniture"),
new("Armchair", "Things", "furniture"),
new("Bookshelf", "Things", "furniture"),
new("Desk", "Things", "furniture"),
new("Chair", "Things", "furniture"),
new("Table", "Things", "furniture"),
new("Stool", "Things", "object"),
new("Cabinet", "Things", "furniture"),
new("Drawer", "Things", "object"),
new("Wardrobe", "Things", "furniture"),
new("Lamp", "Things", "object"),
new("Flashlight", "Things", "object"),
new("Lantern", "Things", "object"),
new("Candle", "Things", "object"),
new("Hammer", "Things", "tool"),
new("Screwdriver", "Things", "tool"),
new("Wrench", "Things", "tool"),
new("Pliers", "Things", "tool"),
new("Saw", "Things", "tool"),
new("Drill", "Things", "tool"),
new("Toolbox", "Things", "object"),
new("Ladder", "Things", "object"),
new("Bucket", "Things", "object"),
new("Mop", "Things", "object"),
new("Broom", "Things", "object"),
new("Vacuum", "Things", "object"),
new("Scissors", "Things", "object"),
new("Ruler", "Things", "object"),
new("Stapler", "Things", "object"),
new("Envelope", "Things", "object"),
new("Stamp", "Things", "object"),
new("Calendar", "Things", "object"),
new("Camera", "Things", "object"),
new("Tripod", "Things", "object"),
new("Binoculars", "Things", "object"),
new("Compass", "Things", "object"),
new("Map", "Things", "object"),
new("Thermometer", "Things", "object"),
new("Calculator", "Things", "object"),
new("Bottle", "Things", "object"),
new("Thermos", "Things", "object"),
new("Mug", "Things", "object"),
new("Cup", "Things", "object"),
new("Glass", "Things", "object"),
new("Plate", "Things", "object"),
new("Bowl", "Things", "object"),
new("Fork", "Things", "object"),
new("Spoon", "Things", "object"),
new("Knife", "Things", "object"),
new("Spatula", "Things", "object"),
new("Frying", "Things", "object"),
new("pan", "Things", "object"),
new("Saucepan", "Things", "object"),
new("Kettle", "Things", "object"),
new("Toaster", "Things", "object"),
new("Blender", "Things", "object"),
new("Refrigerator", "Things", "object"),
new("Freezer", "Things", "object"),
new("Dishwasher", "Things", "object"),
new("Microwave", "Things", "object"),
new("Oven", "Things", "object"),
new("Stove", "Things", "object"),
new("Fan", "Things", "object"),
new("Heater", "Things", "object"),
new("Razor", "Things", "object"),
new("Tent", "Things", "object"),
new("Sleeping", "Things", "object"),
new("bag", "Things", "object"),
new("Cooler", "Things", "object"),
new("Fishing", "Things", "object"),
new("rod", "Things", "object"),
new("Helmet", "Things", "object"),
new("Skateboard", "Things", "object"),
new("Scooter", "Things", "object"),
new("Paddle", "Things", "object"),
new("Oar", "Things", "object"),
new("Surfboard", "Things", "object"),
new("Passport", "Things", "object"),
new("Ticket", "Things", "object"),
new("Raincoat", "Things", "object"),
new("Boots", "Things", "object"),
new("Sneakers", "Things", "object"),
new("Sandals", "Things", "object"),
new("Hat", "Things", "object"),
new("Scarf", "Things", "object"),
new("Gloves", "Things", "object"),
new("Jacket", "Things", "object"),
new("Sweater", "Things", "object"),
new("Remote", "Things", "object"),
new("control", "Things", "object"),
new("Controller", "Things", "object"),
new("Cable", "Things", "object"),
new("Adapter", "Things", "object"),
new("Doorbell", "Things", "object"),
new("Padlock", "Things", "object"),
new("Vase", "Things", "object"),
new("Flowerpot", "Things", "object"),
new("Shovel", "Things", "tool"),
new("Rake", "Things", "tool"),
new("Wheelbarrow", "Things", "object"),
new("Asteroid", "Astronomy", "space"),
new("Dwarf", "Astronomy", "space"),
new("Exoplanet", "Astronomy", "space"),
new("Nebula", "Astronomy", "space"),
new("Supernova", "Astronomy", "space"),
new("Pulsar", "Astronomy", "space"),
new("Quasar", "Astronomy", "space"),
new("Black", "Astronomy", "space"),
new("hole", "Astronomy", "space"),
new("White", "Astronomy", "space"),
new("Red", "Astronomy", "space"),
new("giant", "Astronomy", "space"),
new("Neutron", "Astronomy", "space"),
new("Binary", "Astronomy", "space"),
new("Constellation", "Astronomy", "space"),
new("Orion", "Astronomy", "space"),
new("Andromeda", "Astronomy", "space"),
new("Pleiades", "Astronomy", "space"),
new("Milky", "Astronomy", "space"),
new("Way", "Astronomy", "space"),
new("Solar", "Astronomy", "space"),
new("system", "Astronomy", "space"),
new("Sun", "Astronomy", "space"),
new("Mercury", "Astronomy", "space"),
new("Venus", "Astronomy", "space"),
new("Earth", "Astronomy", "space"),
new("Mars", "Astronomy", "space"),
new("Jupiter", "Astronomy", "space"),
new("Saturn", "Astronomy", "space"),
new("Uranus", "Astronomy", "space"),
new("Neptune", "Astronomy", "space"),
new("Pluto", "Astronomy", "space"),
new("Europa", "Astronomy", "space"),
new("Titan", "Astronomy", "space"),
new("Enceladus", "Astronomy", "space"),
new("Ganymede", "Astronomy", "space"),
new("Callisto", "Astronomy", "space"),
new("Io", "Astronomy", "space"),
new("Triton", "Astronomy", "space"),
new("Phobos", "Astronomy", "space"),
new("Deimos", "Astronomy", "space"),
new("Lunar", "Astronomy", "space"),
new("Corona", "Astronomy", "space"),
new("Sunspot", "Astronomy", "space"),
new("flare", "Astronomy", "space"),
new("wind", "Astronomy", "space"),
new("Aurora", "Astronomy", "space"),
new("Zodiac", "Astronomy", "space"),
new("Orbit", "Astronomy", "space"),
new("Aphelion", "Astronomy", "space"),
new("Perihelion", "Astronomy", "space"),
new("Gravity", "Astronomy", "space"),
new("Light", "Astronomy", "space"),
new("year", "Astronomy", "space"),
new("Parsec", "Astronomy", "space"),
new("Redshift", "Astronomy", "space"),
new("Blueshift", "Astronomy", "space"),
new("Dark", "Astronomy", "space"),
new("matter", "Astronomy", "space"),
new("energy", "Astronomy", "space"),
new("Big", "Astronomy", "space"),
new("Bang", "Astronomy", "space"),
new("Event", "Astronomy", "space"),
new("horizon", "Astronomy", "space"),
new("Singularity", "Astronomy", "space"),
new("Accretion", "Astronomy", "space"),
new("disk", "Astronomy", "space"),
new("Gravitational", "Astronomy", "space"),
new("wave", "Astronomy", "space"),
new("Space-time", "Astronomy", "space"),
new("Wormhole", "Astronomy", "space"),
new("Cosmic", "Astronomy", "space"),
new("ray", "Astronomy", "space"),
new("Gamma", "Astronomy", "space"),
new("X-ray", "Astronomy", "space"),
new("Infrared", "Astronomy", "space"),
new("Observatory", "Astronomy", "equipment"),
new("Planetarium", "Astronomy", "equipment"),
new("Space", "Astronomy", "space"),
new("probe", "Astronomy", "equipment"),
new("Rover", "Astronomy", "equipment"),
new("Lander", "Astronomy", "equipment"),
new("Orbiter", "Astronomy", "equipment"),
new("station", "Astronomy", "equipment"),
new("Astronaut", "Astronomy", "space"),
new("Cosmonaut", "Astronomy", "space"),
new("Spacewalk", "Astronomy", "space"),
new("Spacesuit", "Astronomy", "equipment"),
new("shower", "Astronomy", "space"),
new("Perseid", "Astronomy", "space"),
new("Leonid", "Astronomy", "space"),
new("Geminid", "Astronomy", "space"),
new("Fireball", "Astronomy", "space"),
new("Kuiper", "Astronomy", "space"),
new("belt", "Astronomy", "space"),
new("Oort", "Astronomy", "space"),
new("Equinox", "Astronomy", "space"),
new("Solstice", "Astronomy", "space"),
new("Transit", "Astronomy", "space"),
new("Occultation", "Astronomy", "space"),
new("Magnetosphere", "Astronomy", "space"),
new("Theater", "Entertainment", "performance"),
new("Actor", "Entertainment", "leisure"),
new("Director", "Entertainment", "leisure"),
new("Screenwriter", "Entertainment", "leisure"),
new("Film", "Entertainment", "screen"),
new("Cinema", "Entertainment", "leisure"),
new("Documentary", "Entertainment", "screen"),
new("Animation", "Entertainment", "leisure"),
new("Blockbuster", "Entertainment", "leisure"),
new("Premiere", "Entertainment", "leisure"),
new("Audition", "Entertainment", "leisure"),
new("Casting", "Entertainment", "leisure"),
new("Script", "Entertainment", "leisure"),
new("Soundtrack", "Entertainment", "leisure"),
new("Costume", "Entertainment", "leisure"),
new("Makeup", "Entertainment", "leisure"),
new("Comedy", "Entertainment", "screen"),
new("Drama", "Entertainment", "screen"),
new("Thriller", "Entertainment", "screen"),
new("Horror", "Entertainment", "leisure"),
new("Mystery", "Entertainment", "leisure"),
new("fiction", "Entertainment", "leisure"),
new("Fantasy", "Entertainment", "leisure"),
new("Western", "Entertainment", "leisure"),
new("Adventure", "Entertainment", "leisure"),
new("Musical", "Entertainment", "leisure"),
new("Biopic", "Entertainment", "leisure"),
new("Sequel", "Entertainment", "leisure"),
new("Prequel", "Entertainment", "leisure"),
new("Reboot", "Entertainment", "leisure"),
new("Remake", "Entertainment", "leisure"),
new("Trilogy", "Entertainment", "leisure"),
new("Television", "Entertainment", "screen"),
new("Sitcom", "Entertainment", "screen"),
new("show", "Entertainment", "leisure"),
new("Game", "Entertainment", "leisure"),
new("Talk", "Entertainment", "leisure"),
new("Cartoon", "Entertainment", "screen"),
new("Anime", "Entertainment", "screen"),
new("Manga", "Entertainment", "leisure"),
new("Comic", "Entertainment", "leisure"),
new("book", "Entertainment", "leisure"),
new("Graphic", "Entertainment", "leisure"),
new("novel", "Entertainment", "leisure"),
new("Poetry", "Entertainment", "leisure"),
new("Fairy", "Entertainment", "leisure"),
new("tale", "Entertainment", "leisure"),
new("Myth", "Entertainment", "leisure"),
new("Legend", "Entertainment", "leisure"),
new("Folklore", "Entertainment", "leisure"),
new("Podcast", "Entertainment", "leisure"),
new("Audiobook", "Entertainment", "leisure"),
new("Radio", "Entertainment", "leisure"),
new("Broadcast", "Entertainment", "leisure"),
new("Livestream", "Entertainment", "leisure"),
new("Streamer", "Entertainment", "leisure"),
new("Vlogger", "Entertainment", "leisure"),
new("Acrobat", "Entertainment", "performance"),
new("Clown", "Entertainment", "performance"),
new("Juggler", "Entertainment", "leisure"),
new("Magician", "Entertainment", "performance"),
new("Illusionist", "Entertainment", "leisure"),
new("Puppeteer", "Entertainment", "leisure"),
new("Stand-up", "Entertainment", "leisure"),
new("Improv", "Entertainment", "leisure"),
new("Satire", "Entertainment", "leisure"),
new("Parody", "Entertainment", "leisure"),
new("Carnival", "Entertainment", "leisure"),
new("Parade", "Entertainment", "leisure"),
new("Fair", "Entertainment", "leisure"),
new("Exhibition", "Entertainment", "leisure"),
new("Museum", "Entertainment", "leisure"),
new("Gallery", "Entertainment", "leisure"),
new("Theme", "Entertainment", "leisure"),
new("park", "Entertainment", "leisure"),
new("Roller", "Entertainment", "leisure"),
new("coaster", "Entertainment", "leisure"),
new("Ferris", "Entertainment", "leisure"),
new("wheel", "Entertainment", "leisure"),
new("Carousel", "Entertainment", "leisure"),
new("Escape", "Entertainment", "leisure"),
new("room", "Entertainment", "leisure"),
new("Karaoke", "Entertainment", "leisure"),
new("Talent", "Entertainment", "leisure"),
new("Cosplay", "Entertainment", "leisure"),
new("Convention", "Entertainment", "leisure"),
new("Trivia", "Entertainment", "leisure"),
new("night", "Entertainment", "leisure"),
new("Sleepover", "Entertainment", "leisure"),
new("Picnic", "Entertainment", "leisure"),
new("Treasure", "Entertainment", "leisure"),
new("hunt", "Entertainment", "leisure"),
new("Scavenger", "Entertainment", "leisure"),
new("Chess", "Entertainment", "leisure"),
new("Checkers", "Entertainment", "leisure"),
new("Poker", "Entertainment", "leisure"),
new("Mahjong", "Entertainment", "leisure"),
new("Charades", "Entertainment", "leisure"),
new("Pictionary", "Entertainment", "leisure"),
new("Bingo", "Entertainment", "leisure"),
new("Jigsaw", "Entertainment", "leisure"),
new("puzzle", "Entertainment", "leisure"),
new("Crossword", "Entertainment", "leisure"),
new("Goalie", "Sports", "position"),
new("Goalkeeper", "Sports", "position"),
new("Striker", "Sports", "position"),
new("Defender", "Sports", "position"),
new("Midfielder", "Sports", "position"),
new("Quarterback", "Sports", "position"),
new("Wide receiver", "Sports", "position"),
new("Running back", "Sports", "position"),
new("Pitcher", "Sports", "position"),
new("Catcher", "Sports", "position"),
new("Batter", "Sports", "position"),
new("Umpire", "Sports", "official"),
new("Referee", "Sports", "official"),
new("Coach", "Sports", "person"),
new("Athlete", "Sports", "person"),
new("Team captain", "Sports", "person"),
new("Wayne Gretzky", "Sports", "athlete"),
new("Michael Jordan", "Sports", "athlete"),
new("LeBron James", "Sports", "athlete"),
new("Serena Williams", "Sports", "athlete"),
new("Roger Federer", "Sports", "athlete"),
new("Rafael Nadal", "Sports", "athlete"),
new("Novak Djokovic", "Sports", "athlete"),
new("Tiger Woods", "Sports", "athlete"),
new("Muhammad Ali", "Sports", "athlete"),
new("Usain Bolt", "Sports", "athlete"),
new("Tom Brady", "Sports", "athlete"),
new("Sidney Crosby", "Sports", "athlete"),
new("Connor McDavid", "Sports", "athlete"),
new("Megan Rapinoe", "Sports", "athlete"),
new("Cristiano Ronaldo", "Sports", "athlete"),
new("Lionel Messi", "Sports", "athlete"),
new("Pelé", "Sports", "athlete"),
new("Kobe Bryant", "Sports", "athlete"),
new("Steph Curry", "Sports", "athlete"),
new("Babe Ruth", "Sports", "athlete"),
new("Jackie Robinson", "Sports", "athlete"),
new("Tennis racket", "Sports", "equipment"),
new("Ice skate", "Sports", "equipment"),
new("Hockey stick", "Sports", "equipment"),
new("Puck", "Sports", "equipment"),
new("Soccer ball", "Sports", "equipment"),
new("Basketball", "Sports", "equipment"),
new("Football", "Sports", "equipment"),
new("Baseball bat", "Sports", "equipment"),
new("Baseball glove", "Sports", "equipment"),
new("Golf club", "Sports", "equipment"),
new("Golf ball", "Sports", "equipment"),
new("Tennis ball", "Sports", "equipment"),
new("Shin guards", "Sports", "equipment"),
new("Boxing gloves", "Sports", "equipment"),
new("Snowboard", "Sports", "equipment"),
new("Skis", "Sports", "equipment"),
new("Ski poles", "Sports", "equipment"),
new("Racing bicycle", "Sports", "equipment"),
new("Starting blocks", "Sports", "equipment"),
new("Javelin", "Sports", "equipment"),
new("Shot put", "Sports", "equipment"),
new("Hurdles", "Sports", "equipment"),
new("Volleyball", "Sports", "equipment"),
new("Badminton racket", "Sports", "equipment"),
new("Shuttlecock", "Sports", "equipment"),
new("Cricket bat", "Sports", "equipment"),
new("Cricket ball", "Sports", "equipment"),
new("Curling stone", "Sports", "equipment"),
new("Bowling ball", "Sports", "equipment"),
new("Dart", "Sports", "equipment"),
new("Boxing ring", "Sports", "venue"),
new("Hockey rink", "Sports", "venue"),
new("Soccer field", "Sports", "venue"),
new("Basketball court", "Sports", "venue"),
new("Tennis court", "Sports", "venue"),
new("Golf course", "Sports", "venue"),
new("Baseball diamond", "Sports", "venue"),
new("Swimming pool", "Sports", "venue"),
new("Running track", "Sports", "venue"),
new("Stadium", "Sports", "venue"),
new("Gymnasium", "Sports", "venue"),
new("Skate park", "Sports", "venue"),
new("Olympics", "Sports", "event"),
new("World Cup", "Sports", "event"),
new("Stanley Cup", "Sports", "trophy"),
new("Super Bowl", "Sports", "event"),
new("Wimbledon", "Sports", "event"),
new("Tour de France", "Sports", "event"),
new("Marathon", "Sports", "event"),
new("Triathlon", "Sports", "event"),
new("Penalty kick", "Sports", "play"),
new("Free throw", "Sports", "play"),
new("Home run", "Sports", "play"),
new("Touchdown", "Sports", "play"),
new("Hat trick", "Sports", "achievement"),
new("Knockout", "Sports", "result"),
new("Photo finish", "Sports", "result"),
new("Relay race", "Sports", "event"),
new("Sprint", "Sports", "activity"),
new("Slalom", "Sports", "activity"),
new("Figure skating", "Sports", "activity"),
new("Snowboarding", "Sports", "activity"),
new("Rock climbing", "Sports", "activity"),
new("Mountain biking", "Sports", "activity"),
new("Weightlifting", "Sports", "activity"),
new("Wrestling", "Sports", "activity"),
new("Fencing", "Sports", "activity"),
new("Archery", "Sports", "activity"),
new("Rowing", "Sports", "activity"),
new("Surfing", "Sports", "activity"),
    ];

    private readonly object _gate = new();
    private readonly List<Player> _players = [];
    private readonly List<GameWord> _words = [.. StarterWords];
    private readonly HashSet<string> _usedWordNames = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _eliminatedTokens = new(StringComparer.Ordinal);
    private readonly HashSet<string> _voteRequests = new(StringComparer.Ordinal);
    private readonly HashSet<string> _wordSkipRequests = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _votes = new(StringComparer.Ordinal);
    private int _roundNumber;
    private string? _captainToken;
    private string? _captainName;
    private string? _previousLiarToken;
    private string? _previousWord;
    private string? _firstPlayerToken;
    private string? _firstPlayerName;
    private string? _word;
    private string? _liarToken;
    private string? _liarHint;
    private VoteResult? _lastVoteResult;
    private int _wordVersion;
    private bool _roundInProgress;
    private bool _voteInProgress;
    private bool _playerVotingStarted;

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
    {
        lock (_gate)
        {
            return _words
                .OrderBy(entry => entry.Category, StringComparer.OrdinalIgnoreCase)
                .ThenBy(entry => entry.Word, StringComparer.OrdinalIgnoreCase)
                .Select(entry => new WordCatalogEntry(entry.Word, entry.Category))
                .ToArray();
        }
    }

    public GameWord AddWord(string word, string category, string hint)
    {
        var cleanWord = word.Trim();
        if (cleanWord.Length is < 1 or > 40)
        {
            throw new GameRuleException("Word must be between 1 and 40 characters.");
        }

        var cleanCategory = category.Trim();
        if (cleanCategory.Length is < 1 or > 30)
        {
            throw new GameRuleException("Category must be between 1 and 30 characters.");
        }

        var cleanHint = hint.Trim();
        if (cleanHint.Length is < 1 or > 40)
        {
            throw new GameRuleException("Hint must be between 1 and 40 characters.");
        }

        lock (_gate)
        {
            if (_words.Any(entry => string.Equals(entry.Word, cleanWord, StringComparison.OrdinalIgnoreCase)))
            {
                throw new GameRuleException("That word is already in the list.");
            }

            var entry = new GameWord(cleanWord, cleanCategory, cleanHint);
            _words.Add(entry);
            return entry;
        }
    }

    private GameWord DrawNextWord()
    {
        var availableWords = _words
            .Where(entry => !_usedWordNames.Contains(entry.Word))
            .ToArray();
        if (availableWords.Length == 0)
        {
            _usedWordNames.Clear();
            availableWords = _words
                .Where(entry => !string.Equals(entry.Word, _previousWord, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (availableWords.Length == 0)
            {
                availableWords = _words.ToArray();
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
                throw new GameRuleException("End the current round before starting another.");
            }

            var captain = FindPlayer(token);
            if (_players.Count < 2)
            {
                throw new GameRuleException("At least two players must join before starting.");
            }

            var selectedWord = DrawNextWord();
            _word = selectedWord.Word;
            _liarHint = selectedWord.Hint;
            var possibleLiars = _players
                .Where(player => !string.Equals(player.Token, _previousLiarToken, StringComparison.Ordinal))
                .ToArray();
            _liarToken = possibleLiars[Random.Shared.Next(possibleLiars.Length)].Token;
            _previousLiarToken = _liarToken;
            _captainToken = captain.Token;
            _captainName = captain.Name;
            var firstPlayer = _players[Random.Shared.Next(_players.Count)];
            _firstPlayerToken = firstPlayer.Token;
            _firstPlayerName = firstPlayer.Name;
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

    public GameSnapshot EndRound(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (!string.Equals(token, _captainToken, StringComparison.Ordinal))
            {
                throw new GameRuleException("Only the captain can end the round.");
            }

            EndCurrentRound();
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
                _voteInProgress = true;
                _playerVotingStarted = true;
                _voteRequests.Clear();
                _wordSkipRequests.Clear();
                _votes.Clear();
                _lastVoteResult = null;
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
                _liarHint = selectedWord.Hint;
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
        _captainToken = null;
        _captainName = null;
        _firstPlayerToken = null;
        _firstPlayerName = null;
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
            _players.Select(player => player.Name).ToArray(),
            _words.Count,
            _voteInProgress,
            _roundInProgress && !_playerVotingStarted,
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

public sealed record GameWord(string Word, string Category, string Hint);

public sealed record WordCatalogEntry(string Word, string Category);

public sealed record GameSnapshot(
    int RoundNumber,
    bool RoundInProgress,
    string? CaptainName,
    string? FirstPlayerName,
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
