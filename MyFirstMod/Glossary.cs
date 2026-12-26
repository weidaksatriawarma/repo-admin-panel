using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MyFirstMod;

// Common game words, so that one word gets one colour in hanzi, pinyin and English.
// To add one: the Chinese, then the English forms that may stand for it.
public static class Glossary
{
	private static readonly Dictionary<string, string[]> Words = new[]
	{
		"定制|customize,custom", "外观|appearance", "主|main", "说明|description,explanation",
		"提取点|extraction point", "提取|extract,extraction,extracting", "贵重物品|valuables,valuable", "物品栏|inventory", "抓取力量|strength", "抓取范围|range",
		"冲刺速度|sprint speed", "额外|extra", "跳跃|jump", "翻滚|tumble,roll", "攀爬|climb", "弹射|launch",
		"之翼|wings", "蹲伏|crouch", "恢复|rest,restore", "死后|death", "头部|head", "电量|battery",
		"地图|map", "玩家|player,players", "数量|count,number", "升级|upgrade,upgrades", "范围|range", "冲刺|sprint",
		"零重力|zero gravity", "无人机|drone", "手雷|grenade,grenades", "地雷|mine", "法杖|staff", "手枪|gun,pistol",
		"霰弹枪|shotgun", "麻醉|tranq", "棒球|baseball", "平底锅|frying pan", "大锤|sledge hammer", "锤|hammer",
		"剑|sword", "橡皮|rubber", "鸭|duck", "能量|energy", "水晶|crystal,crystals", "医疗包|health pack",
		"大型|large", "中型|medium", "小型|small", "追踪器|tracker", "胶带|duct taped,duct tape", "人类|human,humans",
		"冲击|shockwave,impact", "眩晕|stun", "爆炸|explosive", "充能|recharge", "充电|charging", "羽毛|feather",
		"无敌|indestructible", "推车|cart", "便携式|pocket", "激光|laser", "加农炮|cannon", "模式|mode",
		"强|strong", "弱|weak", "私人|private", "公开|public", "加入|join", "创建|host,create",
		"新手|beginner", "教程|tutorial", "单人|singleplayer", "多人|multiplayer",
		"退出|quit,exit,leave", "完全|entire,completely", "关闭|close,closed,off", "程序|application,sequence", "自毁|self destruct",
		"确定|sure,confirm", "确认|confirm", "警告|warning", "踢出|kicked", "房主|host", "断开连接|disconnected",
		"断开|disconnected", "原因|cause", "卡在|stuck in", "加载页面|loading", "加载|load,loading", "页面|page",
		"封禁|banned", "版本|version", "错误|error,wrong", "房间|lobby,room,game", "服务器|server", "列表|list",
		"随机匹配|random matchmaking", "随机|randomize,random", "搜索|search", "新建|create new", "玩法|gameplay", "图像|graphics",
		"音频|audio", "控制|controls,control", "语言|language", "切换|toggle", "按住|hold", "极低|very low",
		"极高|very high", "默认|default", "极简|minimal", "完整|full", "窗口化|windowed", "窗口|window",
		"全屏|fullscreen", "无限制|unlimited", "恢复默认设置|reset to default settings", "重置|reset", "选项|settings,options", "设置|settings",
		"提示|tips", "名称|names,name", "瞄准|aim", "灵敏度|sensitivity", "镜头|camera,lens", "平滑度|smoothing",
		"抖动|shake", "噪点|noise", "动感|animation", "反转|invert", "纵向|vertical", "自动|auto",
		"装扮|cosmetics", "垂直同步|vsync", "伽马值|gamma", "最高|max", "帧率|fps", "光照|light",
		"距离|distance", "阴影|shadow", "质量|quality", "动态模糊|motion blur", "畸变|distortion", "色差|chromatic aberration",
		"颗粒|grain", "花屏|glitch", "像素化|pixelation", "镜像|mirror", "主音量|master volume", "音乐|music",
		"音效|sfx", "音量|volume", "近处|proximity", "语音|voice,speech", "文本|text", "麦克风|microphone",
		"按键|button,push", "说话|talk", "按下|press", "新|new", "移动|move,movement,moving", "向前|forward",
		"向后|back", "向左|left", "向右|right", "抓取|grab,grabbing", "旋转|rotate", "推动|push",
		"拉动|pull", "其他|other", "互动|interact", "聊天|chat", "观看|spectate", "下一位|next",
		"上一位|previous", "静音|mute", "表情|expression,expressions", "愤怒|angry", "伤心|sad", "怀疑|suspicious",
		"闭眼|eyes closed", "害怕|scared", "开心|happy", "预设|preset,presets", "手臂|arms,arm", "身体|body",
		"腿部|legs,leg", "选择|select,pick", "颜色|color", "删除|delete", "帽子|hat", "右臂|arm right,right arm",
		"左臂|arm left,left arm", "右腿|leg right,right leg", "左腿|leg left,left leg", "装饰|wear", "涂层|overlay", "头顶|head top",
		"头底|head bottom", "上身|body top", "下身|body bottom", "眼皮|eye lid", "面部|face", "耳朵|ears",
		"眼镜|eyewear", "清除|clear", "更换|change", "密码|password", "跳过|skip", "开始|start,begin",
		"邀请|invite", "离开|leave", "是否|do you,are you", "加载中|loading", "商店|shop", "服务站|service station",
		"地区|regions,region", "最佳|best", "亚洲|asia", "日本|japan", "欧洲|europe", "香港|hong kong",
		"印度|india", "南非|south africa", "南美|south america", "韩国|south korea", "土耳其|turkey", "加拿大|canada",
		"澳大利亚|australia", "美国|usa", "中国|chinese", "大陆|mainland", "东部|east", "西部|west",
		"中南部|south central", "返回|back,go back,return", "继续|continue", "月相|moons,moon", "满月|full moon", "半月|half moon",
		"新月|crescent moon", "超级月亮|super moon", "当前|current", "收获|haul", "存档|save,saves,saved games", "备份|backup",
		"重命名|rename", "点此|click", "损坏|corrupted,broken", "文件|file", "上限|limit", "已达|reached",
		"抱歉|sorry", "一个人|alone", "办成|did", "全新|new", "体积|size", "过大|too big",
		"太满|too full", "锁定|locked", "就绪|ready", "准备|ready", "可用|active", "完成|completed",
		"激活|activated", "目标|focus,goal", "填充|fill", "填满|fill", "清空|empty", "躲避|avoid",
		"寻找|find", "下个|next", "卡车|truck", "购买|buy", "干得漂亮|good job", "查看|check",
		"放入|put,into", "进入|get into,enter", "发送|send", "信息|message", "抚摸|pet", "狗狗|dog",
		"税务官|taxman", "引擎|engine", "启动|starting", "路上|road", "关卡|level", "生命值|health",
		"体力|stamina", "力量|strength", "速度|speed", "结束|over", "游戏|game,games", "信号|signal",
		"离线|offline", "采购|shopping", "清单|list", "载具|vehicle", "加速|accelerate,acceleration", "漂移|drift",
		"点击|click", "振动|vibration", "合并|combined", "分开|separated", "轮盘|wheel", "摇杆|stick",
		"近战|melee", "武器|weapon", "空格键|space", "回车键|enter", "菜单键|menu", "菜单|menu",
		"鼠标|mouse", "左键|left", "中键|middle", "右键|right", "滚轮|scroll", "大写锁定|caps lock",
		"数字锁定|num lock", "小键盘|numpad", "最后|last", "废物|loser,losers", "王者|king", "每个人|everyone",
		"人人|everyone", "都是|a,is", "背叛|betrayed,betrayal", "朋友|friends,friend", "队伍|team", "小队|squad",
		"忘了|forgot", "抛弃|abandoned,left", "为什么|why", "什么|what", "怎么|how,why", "失败|failed",
		"系统|system", "致命|fatal", "检测到|detected", "取消|cancelled", "跳舞|dance", "跑|run",
		"停|stop", "不要|nope,no", "好的|ok", "是的|yes", "算了|no thanks,never mind,no", "大|large,big",
		"小|small", "低|low", "中|medium", "高|high", "开|on", "关|off",
		"右|right", "左|left", "是|yes,is", "否|no", "无|none", "空|empty",
		"三|three", "二|two", "一|one", "重新|again,re", "保存|save", "声音|sound,audio,voice",
		"画面|graphics,screen", "显示|display,show", "亮度|brightness", "画质|quality", "分辨率|resolution", "好友|friends,friend",
		"价格|price,cost", "钱|money", "价值|value,worth", "撤离点|extraction point", "撤离|extract,extraction", "货物|cargo,goods",
		"物品|items,item", "道具|items,item", "背包|inventory,backpack", "手推车|cart", "怪物|monsters,monster", "敌人|enemies,enemy",
		"死亡|death,dead,die", "复活|revive", "治疗|heal,healing", "生命|health,life", "蹲下|crouch", "奔跑|sprint,run",
		"行走|walk", "推|push", "拉|pull", "拿起|pick up", "丢弃|drop", "投掷|throw",
		"交互|interact", "手电筒|flashlight", "枪|gun", "弹药|ammo", "门|door", "打开|open",
		"开启|on,enable", "成功|success", "等待|wait,waiting", "帮助|help", "服装|outfit",
		"胳膊|arms,arm", "腿|legs,leg", "世界|world", "收集|collect", "任务|task,mission", "时间|time",
		"单人游戏|singleplayer", "新手教程|tutorial", "定制外观|customize", "游戏设置|settings", "跟|with", "路人|random", "匹配|playing,matchmaking,match", "可能|may,might", "碰到|come across,run into", "挂狗|cheaters,cheater", "或者|or", "喷子|really mean people,mean people", "明白|understand", "已完成|completed", "现在|now", "机械爪|grabber", "过载|overcharge,overcharging,overload", "受到|take,takes", "伤害|damage", "减少|less,reduced", "坑|pits,pit", "加快|increase,faster", "掉入|from,fall into", "月相说明|active moons", "除颤仪|defibro,defibrillator", "用|with,use", "所有|all,every", "你|you,your", "我|i,me,my", "请|please", "不|not,no"
	}.Select(line => line.Split('|')).ToDictionary(parts => parts[0], parts => parts[1].Split(','));

	private const int Longest = 7;

	// A colour number for every hanzi in the line: hanzi of one word share it.
	public static int[] Colour(string line, List<(int colour, string[] english)> found)
	{
		List<int> colours = new List<int>();
		int next = 0;
		for (int i = 0; i < line.Length; )
		{
			if (!Pinyin.IsHanzi(line[i]))
			{
				i++;
				continue;
			}
			string[] english = null;
			int length = System.Math.Min(Longest, line.Length - i);
			while (length > 0 && !Words.TryGetValue(line.Substring(i, length), out english))
			{
				length--;
			}
			// Not in the list: the pinyin table still knows where the word ends.
			if (length == 0)
			{
				length = Pinyin.WordLength(line, i);
			}
			// Character by character, so each syllable points at its own hanzi.
			if (Settings.Colouring.Value == Settings.ByCharacter)
			{
				for (int k = 0; k < length; k++)
				{
					colours.Add(next++);
				}
				i += length;
				continue;
			}
			if (english != null)
			{
				found.Add((next, english));
			}
			colours.AddRange(Enumerable.Repeat(next++, length));
			i += length;
		}
		return colours.ToArray();
	}

	// Gives the English words the colour of the Chinese word they stand for.
	public static string Highlight(string english, List<(int colour, string[] english)> found, int[] colours)
	{
		// English only takes part when colours stand for words.
		if (Settings.Colouring.Value != Settings.ByWord)
		{
			return english;
		}
		// A line that is a single word means the whole of the English, whatever the list says.
		if (colours.Length > 0 && colours.All(colour => colour == colours[0]))
		{
			return Pinyin.Paint(english, colours[0]);
		}
		var marks = new List<(int start, int length, int colour)>();
		foreach (var (colour, forms) in found)
		{
			foreach (string form in forms)
			{
				Match match = Regex.Matches(english, @"\b" + Regex.Escape(form) + @"\b", RegexOptions.IgnoreCase).Cast<Match>()
					.FirstOrDefault(m => !marks.Any(mark => m.Index < mark.start + mark.length && mark.start < m.Index + m.Length));
				if (match != null)
				{
					marks.Add((match.Index, match.Length, colour));
					break;
				}
			}
		}
		foreach (var (start, length, colour) in marks.OrderByDescending(mark => mark.start))
		{
			english = english.Substring(0, start) + Pinyin.Paint(english.Substring(start, length), colour) + english.Substring(start + length);
		}
		return english;
	}
}
