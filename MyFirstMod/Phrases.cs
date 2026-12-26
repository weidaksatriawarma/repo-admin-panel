namespace MyFirstMod;

public readonly struct Phrase
{
	public readonly string Chinese, Pinyin, English, Indonesian;

	public Phrase(string chinese, string pinyin, string english, string indonesian)
	{
		Chinese = chinese;
		Pinyin = pinyin;
		English = english;
		Indonesian = indonesian;
	}
}

// Words and sentences for the Learn tab. To add one: Chinese, pinyin, English, Indonesian.
public static class Phrases
{
	public static readonly string[] Groups =
	{
		"Playing together", "Loot and carrying", "Monsters and danger", "Reactions", "In the game", "Greetings", "About me", "Feelings", "Food and drink", "Time and numbers", "Places and travel", "Work and study", "Chatting online", "Everyday", "Panel words"
	};

	public static readonly Phrase[][] All =
	{
		new[]
		{
			new Phrase("帮帮我！", "bāng bāng wǒ!", "Help me!", "Tolong aku!"),
			new Phrase("跟我来。", "gēn wǒ lái.", "Follow me.", "Ikuti aku."),
			new Phrase("等一下。", "děng yí xià.", "Wait a moment.", "Tunggu sebentar."),
			new Phrase("快跑！", "kuài pǎo!", "Run!", "Cepat lari!"),
			new Phrase("小心！", "xiǎo xīn!", "Be careful!", "Hati-hati!"),
			new Phrase("你在哪里？", "nǐ zài nǎ lǐ?", "Where are you?", "Kamu di mana?"),
			new Phrase("我在这里。", "wǒ zài zhè lǐ.", "I am here.", "Aku di sini."),
			new Phrase("给我治疗一下。", "gěi wǒ zhì liáo yí xià.", "Please heal me.", "Tolong sembuhkan aku."),
			new Phrase("别出声！", "bié chū shēng!", "Be quiet!", "Jangan bersuara!"),
			new Phrase("干得好！", "gàn de hǎo!", "Well done!", "Kerja bagus!"),
			new Phrase("我们走吧！", "wǒ men zǒu ba!", "Let's go!", "Ayo pergi!"),
			new Phrase("快来！", "kuài lái!", "Come quickly!", "Cepat ke sini!"),
			new Phrase("别走！", "bié zǒu!", "Don't go!", "Jangan pergi!"),
			new Phrase("跟着我。", "gēn zhe wǒ.", "Stay with me.", "Tetap bersamaku."),
			new Phrase("你先走。", "nǐ xiān zǒu.", "You go first.", "Kamu duluan."),
			new Phrase("我来了。", "wǒ lái le.", "I'm coming.", "Aku datang."),
			new Phrase("救救我！", "jiù jiu wǒ!", "Save me!", "Selamatkan aku!"),
			new Phrase("我快死了。", "wǒ kuài sǐ le.", "I'm almost dead.", "Aku hampir mati."),
			new Phrase("我需要帮助。", "wǒ xū yào bāng zhù.", "I need help.", "Aku butuh bantuan."),
			new Phrase("你没事吧？", "nǐ méi shì ba?", "Are you okay?", "Kamu tidak apa-apa?")
		},
		new[]
		{
			new Phrase("帮我抬一下。", "bāng wǒ tái yí xià.", "Help me lift this.", "Bantu aku angkat ini."),
			new Phrase("这个很贵。", "zhè ge hěn guì.", "This one is valuable.", "Yang ini mahal."),
			new Phrase("太重了！", "tài zhòng le!", "Too heavy!", "Terlalu berat!"),
			new Phrase("轻一点。", "qīng yì diǎn.", "Gently.", "Pelan-pelan."),
			new Phrase("别摔坏了！", "bié shuāi huài le!", "Don't break it!", "Jangan sampai rusak!"),
			new Phrase("放进推车里。", "fàng jìn tuī chē lǐ.", "Put it in the cart.", "Taruh di troli."),
			new Phrase("把它给我。", "bǎ tā gěi wǒ.", "Give it to me.", "Berikan padaku."),
			new Phrase("拿着这个。", "ná zhe zhè ge.", "Hold this.", "Pegang ini."),
			new Phrase("钱够了。", "qián gòu le.", "We have enough money.", "Uangnya sudah cukup."),
			new Phrase("回卡车吧。", "huí kǎ chē ba.", "Back to the truck.", "Kembali ke truk.")
		},
		new[]
		{
			new Phrase("有怪物！", "yǒu guài wu!", "There's a monster!", "Ada monster!"),
			new Phrase("它来了！", "tā lái le!", "It's coming!", "Dia datang!"),
			new Phrase("快躲起来！", "kuài duǒ qǐ lái!", "Hide!", "Cepat sembunyi!"),
			new Phrase("别动！", "bié dòng!", "Don't move!", "Jangan bergerak!"),
			new Phrase("蹲下！", "dūn xià!", "Crouch!", "Jongkok!"),
			new Phrase("在我后面！", "zài wǒ hòu miàn!", "It's behind me!", "Di belakangku!"),
			new Phrase("打它！", "dǎ tā!", "Hit it!", "Pukul dia!"),
			new Phrase("太可怕了。", "tài kě pà le.", "So scary.", "Seram sekali."),
			new Phrase("安全了。", "ān quán le.", "It's safe now.", "Sudah aman."),
			new Phrase("我们死定了。", "wǒ men sǐ dìng le.", "We're doomed.", "Tamatlah kita.")
		},
		new[]
		{
			new Phrase("太好了！", "tài hǎo le!", "Great!", "Bagus sekali!"),
			new Phrase("哈哈哈！", "hā hā hā!", "Hahaha!", "Hahaha!"),
			new Phrase("天啊！", "tiān a!", "Oh my god!", "Ya ampun!"),
			new Phrase("不会吧！", "bú huì ba!", "No way!", "Masa sih!"),
			new Phrase("厉害！", "lì hai!", "Awesome!", "Hebat!"),
			new Phrase("是我的错。", "shì wǒ de cuò.", "My fault.", "Salahku."),
			new Phrase("没问题。", "méi wèn tí.", "No problem.", "Tidak masalah."),
			new Phrase("好的。", "hǎo de.", "Okay.", "Baik."),
			new Phrase("不行。", "bù xíng.", "No, that won't work.", "Tidak bisa."),
			new Phrase("再来一次！", "zài lái yí cì!", "One more time!", "Sekali lagi!")
		},
		new[]
		{
			new Phrase("怪物", "guài wu", "monster", "monster"),
			new Phrase("卡车", "kǎ chē", "truck", "truk"),
			new Phrase("商店", "shāng diàn", "shop", "toko"),
			new Phrase("钱", "qián", "money", "uang"),
			new Phrase("生命值", "shēng mìng zhí", "health", "darah"),
			new Phrase("体力", "tǐ lì", "stamina", "stamina"),
			new Phrase("武器", "wǔ qì", "weapon", "senjata"),
			new Phrase("枪", "qiāng", "gun", "pistol"),
			new Phrase("门", "mén", "door", "pintu"),
			new Phrase("撤离点", "chè lí diǎn", "extraction point", "titik ekstraksi"),
			new Phrase("贵重物品", "guì zhòng wù pǐn", "valuables", "barang berharga"),
			new Phrase("推车", "tuī chē", "cart", "troli"),
			new Phrase("无人机", "wú rén jī", "drone", "drone"),
			new Phrase("手雷", "shǒu léi", "grenade", "granat"),
			new Phrase("地雷", "dì léi", "mine", "ranjau"),
			new Phrase("医疗包", "yī liáo bāo", "health pack", "kotak medis"),
			new Phrase("关卡", "guān qiǎ", "level", "level"),
			new Phrase("升级", "shēng jí", "upgrade", "peningkatan"),
			new Phrase("地图", "dì tú", "map", "peta"),
			new Phrase("钥匙", "yào shi", "key", "kunci")
		},
		new[]
		{
			new Phrase("早上好", "zǎo shang hǎo", "good morning", "selamat pagi"),
			new Phrase("下午好", "xià wǔ hǎo", "good afternoon", "selamat sore"),
			new Phrase("晚上好", "wǎn shang hǎo", "good evening", "selamat malam"),
			new Phrase("晚安", "wǎn ān", "good night", "selamat tidur"),
			new Phrase("你好吗？", "nǐ hǎo ma?", "How are you?", "Apa kabar?"),
			new Phrase("我很好。", "wǒ hěn hǎo.", "I'm fine.", "Aku baik."),
			new Phrase("好久不见。", "hǎo jiǔ bú jiàn.", "Long time no see.", "Lama tidak jumpa."),
			new Phrase("明天见。", "míng tiān jiàn.", "See you tomorrow.", "Sampai besok."),
			new Phrase("欢迎！", "huān yíng!", "Welcome!", "Selamat datang!"),
			new Phrase("请进。", "qǐng jìn.", "Please come in.", "Silakan masuk.")
		},
		new[]
		{
			new Phrase("你叫什么名字？", "nǐ jiào shén me míng zi?", "What's your name?", "Siapa namamu?"),
			new Phrase("我叫伟达。", "wǒ jiào wěi dá.", "My name is Weida.", "Namaku Weida."),
			new Phrase("你是哪国人？", "nǐ shì nǎ guó rén?", "Where are you from?", "Kamu orang mana?"),
			new Phrase("我是印尼人。", "wǒ shì yìn ní rén.", "I'm Indonesian.", "Aku orang Indonesia."),
			new Phrase("我住在巴厘岛。", "wǒ zhù zài bā lí dǎo.", "I live in Bali.", "Aku tinggal di Bali."),
			new Phrase("我会说英语。", "wǒ huì shuō yīng yǔ.", "I can speak English.", "Aku bisa bahasa Inggris."),
			new Phrase("我在学中文。", "wǒ zài xué zhōng wén.", "I'm learning Chinese.", "Aku sedang belajar Mandarin."),
			new Phrase("我中文不好。", "wǒ zhōng wén bù hǎo.", "My Chinese isn't good.", "Mandarinku belum bagus."),
			new Phrase("请说慢一点。", "qǐng shuō màn yì diǎn.", "Please speak slowly.", "Tolong bicara pelan-pelan."),
			new Phrase("很高兴认识你。", "hěn gāo xìng rèn shi nǐ.", "Nice to meet you.", "Senang berkenalan.")
		},
		new[]
		{
			new Phrase("我很开心。", "wǒ hěn kāi xīn.", "I'm happy.", "Aku senang."),
			new Phrase("我很累。", "wǒ hěn lèi.", "I'm tired.", "Aku capek."),
			new Phrase("我饿了。", "wǒ è le.", "I'm hungry.", "Aku lapar."),
			new Phrase("我渴了。", "wǒ kě le.", "I'm thirsty.", "Aku haus."),
			new Phrase("我困了。", "wǒ kùn le.", "I'm sleepy.", "Aku ngantuk."),
			new Phrase("我很忙。", "wǒ hěn máng.", "I'm busy.", "Aku sibuk."),
			new Phrase("我很无聊。", "wǒ hěn wú liáo.", "I'm bored.", "Aku bosan."),
			new Phrase("别担心。", "bié dān xīn.", "Don't worry.", "Jangan khawatir."),
			new Phrase("我喜欢你。", "wǒ xǐ huan nǐ.", "I like you.", "Aku suka kamu."),
			new Phrase("我想你。", "wǒ xiǎng nǐ.", "I miss you.", "Aku kangen kamu.")
		},
		new[]
		{
			new Phrase("你吃饭了吗？", "nǐ chī fàn le ma?", "Have you eaten?", "Sudah makan?"),
			new Phrase("米饭", "mǐ fàn", "rice", "nasi"),
			new Phrase("面条", "miàn tiáo", "noodles", "mi"),
			new Phrase("水", "shuǐ", "water", "air"),
			new Phrase("咖啡", "kā fēi", "coffee", "kopi"),
			new Phrase("茶", "chá", "tea", "teh"),
			new Phrase("鸡肉", "jī ròu", "chicken", "ayam"),
			new Phrase("好吃！", "hǎo chī!", "Delicious!", "Enak!"),
			new Phrase("不要辣。", "bú yào là.", "Not spicy, please.", "Jangan pedas."),
			new Phrase("买单！", "mǎi dān!", "The bill, please!", "Minta bonnya!")
		},
		new[]
		{
			new Phrase("现在几点？", "xiàn zài jǐ diǎn?", "What time is it?", "Jam berapa sekarang?"),
			new Phrase("今天", "jīn tiān", "today", "hari ini"),
			new Phrase("明天", "míng tiān", "tomorrow", "besok"),
			new Phrase("昨天", "zuó tiān", "yesterday", "kemarin"),
			new Phrase("一二三", "yī èr sān", "one two three", "satu dua tiga"),
			new Phrase("四五六", "sì wǔ liù", "four five six", "empat lima enam"),
			new Phrase("七八九十", "qī bā jiǔ shí", "seven eight nine ten", "tujuh delapan sembilan sepuluh"),
			new Phrase("一百", "yì bǎi", "one hundred", "seratus"),
			new Phrase("一千", "yì qiān", "one thousand", "seribu"),
			new Phrase("星期天", "xīng qī tiān", "Sunday", "hari Minggu")
		},
		new[]
		{
			new Phrase("厕所在哪里？", "cè suǒ zài nǎ lǐ?", "Where is the toilet?", "Toilet di mana?"),
			new Phrase("左边", "zuǒ biān", "left side", "sebelah kiri"),
			new Phrase("右边", "yòu biān", "right side", "sebelah kanan"),
			new Phrase("前面", "qián miàn", "in front", "di depan"),
			new Phrase("后面", "hòu miàn", "behind", "di belakang"),
			new Phrase("机场", "jī chǎng", "airport", "bandara"),
			new Phrase("酒店", "jiǔ diàn", "hotel", "hotel"),
			new Phrase("海滩", "hǎi tān", "beach", "pantai"),
			new Phrase("多少钱？", "duō shao qián?", "How much is it?", "Berapa harganya?"),
			new Phrase("太贵了。", "tài guì le.", "Too expensive.", "Terlalu mahal.")
		},
		new[]
		{
			new Phrase("你做什么工作？", "nǐ zuò shén me gōng zuò?", "What's your job?", "Kerja apa?"),
			new Phrase("公司", "gōng sī", "company", "perusahaan"),
			new Phrase("电脑", "diàn nǎo", "computer", "komputer"),
			new Phrase("手机", "shǒu jī", "phone", "ponsel"),
			new Phrase("学校", "xué xiào", "school", "sekolah"),
			new Phrase("老师", "lǎo shī", "teacher", "guru"),
			new Phrase("学生", "xué sheng", "student", "pelajar"),
			new Phrase("开会", "kāi huì", "have a meeting", "rapat"),
			new Phrase("下班了。", "xià bān le.", "Work is over.", "Sudah pulang kerja."),
			new Phrase("加油！", "jiā yóu!", "You can do it!", "Semangat!")
		},
		new[]
		{
			new Phrase("你有微信吗？", "nǐ yǒu wēi xìn ma?", "Do you have WeChat?", "Punya WeChat?"),
			new Phrase("加个好友吧。", "jiā ge hǎo yǒu ba.", "Let's add each other.", "Ayo berteman."),
			new Phrase("网络很卡。", "wǎng luò hěn kǎ.", "The internet is laggy.", "Internetnya lemot."),
			new Phrase("听得见吗？", "tīng de jiàn ma?", "Can you hear me?", "Kedengaran tidak?"),
			new Phrase("我听不见。", "wǒ tīng bú jiàn.", "I can't hear you.", "Aku tidak dengar."),
			new Phrase("等我一会儿。", "děng wǒ yí huì er.", "Give me a moment.", "Tunggu aku sebentar."),
			new Phrase("我得走了。", "wǒ děi zǒu le.", "I have to go.", "Aku harus pergi."),
			new Phrase("下次再玩。", "xià cì zài wán.", "Let's play again.", "Main lagi lain kali."),
			new Phrase("玩得很开心。", "wán de hěn kāi xīn.", "That was fun.", "Seru sekali."),
			new Phrase("谢谢你陪我。", "xiè xie nǐ péi wǒ.", "Thanks for keeping me company.", "Makasih sudah menemani.")
		},
		new[]
		{
			new Phrase("你好", "nǐ hǎo", "hello", "halo"),
			new Phrase("谢谢", "xiè xie", "thank you", "terima kasih"),
			new Phrase("对不起", "duì bu qǐ", "sorry", "maaf"),
			new Phrase("没关系", "méi guān xi", "it's all right", "tidak apa-apa"),
			new Phrase("再见", "zài jiàn", "goodbye", "sampai jumpa"),
			new Phrase("朋友", "péng you", "friend", "teman"),
			new Phrase("工作", "gōng zuò", "work", "kerja"),
			new Phrase("休息", "xiū xi", "rest", "istirahat"),
			new Phrase("我不知道。", "wǒ bù zhī dào.", "I don't know.", "Aku tidak tahu."),
			new Phrase("请再说一遍。", "qǐng zài shuō yí biàn.", "Please say that again.", "Tolong ulangi lagi.")
		},
		new[]
		{
			new Phrase("玩家", "wán jiā", "player", "pemain"),
			new Phrase("移动", "yí dòng", "move", "gerak"),
			new Phrase("好友", "hǎo yǒu", "friend (in a game)", "teman"),
			new Phrase("视角", "shì jiǎo", "view", "tampilan"),
			new Phrase("队伍", "duì wu", "team", "tim"),
			new Phrase("物品", "wù pǐn", "items", "barang"),
			new Phrase("世界", "shì jiè", "world", "dunia"),
			new Phrase("关于", "guān yú", "about", "tentang"),
			new Phrase("打开", "dǎ kāi", "open", "buka"),
			new Phrase("关闭", "guān bì", "close", "tutup")
		}
	};
}
