using static CountyMystery.UI.ChapterOne;
using Color = UnityEngine.Color;
using Rect = UnityEngine.Rect;

namespace CountyMystery.UI
{
    internal static partial class ChapterTwo
    {
        private const string Window = Art + "ClassroomWindow";
        private const string Belly = Art + "BellyGhost";
        private const string SealedAlley = Art + "PoliceTapeAlley";
        private const string Groceries = Art + "TeacherGroceries";
        private const string LitHome = Art + "HomeFoyerLit";
        private static readonly Color LateDay = new Color(.88f, .80f, .73f);

        internal static readonly Node BackThroughTheAlley = new Node("2-3", "重过小巷", "周一中午至放学后",
            "同学们把值日的活留给我。放学抄近路时，我又走到了昨晚那条小巷。", SealedAlley,
            new Shot("教室 · 周一中午", Classroom, Ming, null, Color.white,
                new Beat(Voice.Narration, "饭盒盖接连扣上，走廊里传来踢球的声音。", Sfx + "Desks"),
                new Beat(Voice.ClassmateA, "小明，黑板我擦过了。窗户上那块儿你够得着吧？"),
                new Beat(Voice.ClassmateB, "你倒纸篓的时候顺便帮我倒一下这个。我把袋子搁门口了。"),
                new Beat(Voice.Narration, "我刚把抹布拧干。等我抬起头，门口已经摆了两袋垃圾。"),
                new Beat(Voice.ClassmateACorridor, "球给我留着！我来了！", "Chase"),
                new Beat(Voice.Narration, "两串脚步声跑远。教室里只剩挂钟声。", Sfx + "Clock"),
                new Beat(Voice.Thought, "擦完窗户再一起扔吧。省得跑两趟。")),
            new Shot("教室窗边", Window, Ming, null, Color.white,
                new Beat(Voice.Narration, "我走到窗边。抹布擦过玻璃，留下一道水印。", Sfx + "WipeGlass", Motion.Step)),
            new Shot("玻璃倒影", Window, null, Belly, Color.white, new Rect(.636f, .493f, .154f, .286f),
                new Beat(Voice.Narration, "玻璃的倒影里，大肚鬼从教室后门经过。"),
                new Beat(Voice.Narration, "我以为还有人没走，扭头看了一眼。")),
            new Shot("教室窗边", Window, Ming, Belly, Color.white,
                new Beat(Voice.Narration, "大肚鬼停住，慢慢转过来，突然低吼了一声。我往后一晃，手里的抹布掉到地上。", Sfx + "LowGrowl", Motion.Stumble),
                new Beat(Voice.Narration, "拖把就靠在我腿边。我一伸手就能摸到。",
                    decision: new Decision("用拖把攻击", "不做行动", continueWithSecond: true)),
                new Beat(Voice.Thought, "向老师说，往有人的地方走。"),
                new Beat(Voice.Thought, "门就在它后面。"),
                new Beat(Voice.Narration, "我扶着窗台，没动。过了一会儿，大肚鬼转过去，沿着走廊继续往前走。", "FootstepsAway", Motion.RightRecoil)),
            new Shot("教室 · 午休", Window, Ming, null, Color.white,
                new Beat(Voice.Narration, "脚步声渐远。操场上传来一声哨响。", Sfx + "YardWhistle"),
                new Beat(Voice.ClassmateBCorridor, "小明！后门别锁啊，我水壶还在里头！"),
                new Beat(Voice.Narration, "我弯腰把抹布捡起来。窗户上那道水印已经快干了。"),
                new Beat(Voice.XiaoMing, "……没锁。")),
            new Shot("小卖部附近 · 周一放学后", "ShopStreet", Ming, null, LateDay,
                new Beat(Voice.Narration, "路口有自行车铃声。我走进小卖部旁的窄路，街上的声音渐渐变轻。", "Bicycle", Motion.Step),
                new Beat(Voice.Thought, "从这儿走快一点。应该还来得及。")),
            new Shot("小巷外 · 警戒带", SealedAlley, Ming, null, Color.white,
                new Beat(Voice.Narration, "警戒带被风吹得拍在墙上。我停下脚。", Sfx + "TapeFlutter"),
                new Beat(Voice.Narration, "昨天那只鞋不见了。墙边还留着一小片空地，我一眼就认出来了。")),
            new Shot("小巷外 · 警戒带", SealedAlley, Ming, Groceries, Color.white,
                new Beat(Voice.XiangQing, "小明？"),
                new Beat(Voice.XiangQing, "你怎么走到这儿来了？早上还跟你们说过，围起来的地方别进去。"),
                new Beat(Voice.XiaoMing, "我想早点回家。"),
                new Beat(Voice.XiangQing, "那从墙外边绕，走到头也能拐出去。吃饭了没？我家离这儿不远，今天买的菜有点多。你要不要过来吃一口？"),
                new Beat(Voice.Narration, "我朝回家的方向看了一眼。风一吹，警戒带又拍了一下墙。", Sfx + "TapeFlutter", Motion.Look),
                new Beat(Voice.Thought, "昨天回来晚了。"),
                new Beat(Voice.Thought, "今天得早点把门打开。", decision: new Decision("同意", "拒绝", continueWithSecond: true)),
                new Beat(Voice.XiaoMing, "不用了……我得回去了。"),
                new Beat(Voice.XiangQing, "好。袋子拎久了我手也酸，等下回吧。你绕出去以后往亮的地方走，那边有路灯。"),
                new Beat(Voice.Narration, "我点点头。向青往旁边让开，塑料袋擦过裤腿。", Sfx + "PlasticRustle")),
            new Shot("小明家 · 周一傍晚", "HomeFoyer", Ming, null, Color.white,
                new Beat(Voice.Narration, "钥匙转动。门开了一条缝，屋里没有动静。", "Latch"),
                new Beat(Voice.Narration, "我站在门口等了一会儿。"),
                new Beat(Voice.XiaoMing, "……爸？"),
                new Beat(Voice.Narration, "没有回应。楼上有人放下锅盖，隔着天花板响了一声。", "Thud")),
            new Shot("小明家 · 客厅", LitHome, Ming, null, Color.white,
                new Beat(Voice.Narration, "我把客厅灯打开。椅子底下还躺着昨晚滚过去的空瓶子，椅子上是空的。"),
                new Beat(Voice.Narration, "我松开一直攥着的书包带。书包轻轻落到地上。", "Thud"),
                new Beat(Voice.Thought, "今天它没回来。")));
    }
}
