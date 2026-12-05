using static CountyMystery.UI.ChapterOne;
using Color = UnityEngine.Color;

namespace CountyMystery.UI
{
    internal static partial class ChapterTwo
    {
        private const string SchoolEntrance = Art + "SchoolEntrance";
        private const string Wardrobe = Art + "WardrobeEvidence";

        internal static readonly Node WalkingHome = new Node("2-6", "放学同行", "周二放学后",
            "向老师说要送我回家。经过小巷时，他慢了半步。", SchoolEntrance,
            new Shot("教学楼门口 · 周二放学后", SchoolEntrance, Ming, null, Color.white,
                new Beat(Voice.Narration, "有人边下楼边喊着明天见。我在门口停下，换了一边肩膀背书包。", "Footsteps", Motion.Step)),
            new Shot("教学楼门口 · 周二放学后", SchoolEntrance, Ming, Teacher, Color.white,
                new Beat(Voice.XiangQing, "小明，等一下。今天我送你回去吧。"),
                new Beat(Voice.Narration, "我看了看校门口。他们都三三两两地出去了。", decision: new Decision("同意", "拒绝")),
                new Beat(Voice.XiaoMing, "……好。"),
                new Beat(Voice.Narration, "向老师走到我身侧。两串脚步声一前一后响起。", Sfx + "PairedSteps", Motion.Step)),
            new Shot("小卖部附近", "ShopStreet", Ming, Teacher, new Color(.88f, .80f, .73f),
                new Beat(Voice.Narration, "我们走过小卖部。冰柜的嗡鸣隔着店门传出来。再往前，警戒带还系在原来的地方。", Sfx + "FreezerHum"),
                new Beat(Voice.XiangQing, "昨天后来从哪边绕回去的？"),
                new Beat(Voice.XiaoMing, "从墙外边。路灯亮的那边。"),
                new Beat(Voice.XiangQing, "那就好。")),
            new Shot("小巷外 · 警戒带", SealedAlley, Ming, Teacher, Color.white,
                new Beat(Voice.Narration, "两串脚步声继续往前。经过巷口时，向青慢了半步。", Sfx + "PairedSteps"),
                new Beat(Voice.XiangQing, "小明，你在学校能看见那些东西。那这条巷子里呢？你在这儿见过鬼吗？"),
                new Beat(Voice.Narration, "我又看了一眼墙边。那天晚上，那个人转过来之前，我只看清了棕色的袖子。",
                    decision: new Decision("实话实说", "说见过")),
                new Beat(Voice.XiaoMing, "没有。"),
                new Beat(Voice.XiangQing, "一次也没有？"),
                new Beat(Voice.XiaoMing, "……嗯。"),
                new Beat(Voice.Narration, "向青朝巷子那边看了一眼，又转回来。"),
                new Beat(Voice.XiangQing, "走吧。前面那块砖翘起来了，别绊着。")),
            new Shot("居民楼下 · 傍晚", "ApartmentEntry", Ming, Teacher, Color.white,
                new Beat(Voice.Narration, "楼上有人在厨房切菜，隔着窗户传来闷闷的响声。", Sfx + "DeskKnock"),
                new Beat(Voice.XiangQing, "到这儿就行了吧？你上去慢一点。"),
                new Beat(Voice.XiaoMing, "谢谢老师。")),
            new Shot("小明家 · 客厅", LitHome, Ming, null, Color.white,
                new Beat(Voice.Narration, "目送向老师离开，我上楼开了门。", "Latch", Motion.Step),
                new Beat(Voice.Narration, "屋里还是空的。我先去厨房看了一眼。锅盖一掀，里面只有早上剩的半碗水。"),
                new Beat(Voice.Narration, "我放回锅盖，把书包搁到椅子上，从裤兜里摸出一枚硬币，放在桌角。", Sfx + "Coin"),
                new Beat(Voice.Thought, "就这一块了。"),
                new Beat(Voice.Thought, "今天买了吃的，明天中午怎么办？")),
            new Shot("父亲的房间", Art + "FatherBedroom", Ming, null, Color.white,
                new Beat(Voice.Narration, "我拉开抽屉，里面的旧票据哗啦一响。", Sfx + "Drawer"),
                new Beat(Voice.Narration, "我记得爸爸有时候会把零钱夹在抽屉里。翻到最底下，只摸到两颗掉下来的扣子。")),
            new Shot("父亲的房间 · 衣柜", Wardrobe, null, null, Color.white,
                new Beat(Voice.Narration, "衣柜门拉开，合页响了一声。叠起来的衣服下面露出几张纸币的边。", "Scrape"),
                new Beat(Voice.Narration, "我把最上面那张抽出来。衣服跟着滑下来一点，露出压在底下的一只棕色袖子。")),
            new Shot("周日夜里 · 巷内闪回", "AlleyCG", null, null, new Color(.72f, .76f, .89f),
                new Beat(Voice.Narration, "我一下又想起了巷子里那件棕色皮衣。")),
            new Shot("父亲的房间 · 衣柜", Wardrobe, null, null, Color.white,
                new Beat(Voice.Thought, "爸爸也有一件这个颜色的。"),
                new Beat(Voice.Narration, "我捏了一下袖口。巷子里太黑了，我想不起那人的袖口是不是也有这道缝线。", codex: CodexCue.CoatAtHome)),
            new Shot("父亲的房间", Art + "FatherBedroom", Ming, null, Color.white,
                new Beat(Voice.Narration, "我把衣服塞回去，关上柜门。纸币在手里折了两折。", "Latch"),
                new Beat(Voice.Narration, "我把钱塞进书包最里面的小兜。拉链拉到一半，又拉开摸了一下。钱还在。", Sfx + "Zipper", codex: CodexCue.MoneyTaken)),
            new Shot("父亲的房间", null, null, null, Color.white,
                new Beat(Voice.Narration, "我把拉链拉到底。", Sfx + "Zipper")));
    }
}
