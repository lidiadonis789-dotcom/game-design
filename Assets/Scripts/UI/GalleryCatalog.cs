using System;

namespace CountyMystery.UI
{
    internal static class GalleryCatalog
    {
        internal sealed class Entry
        {
            internal readonly string Id, Title, Description;
            internal readonly int Chapter;

            internal Entry(string id, string title, int chapter, string description)
            {
                Id = id;
                Title = title;
                Chapter = chapter;
                Description = description;
            }
        }

        // Resource paths are stable collection IDs. Reused shots share one discovery.
        internal static readonly Entry[] Entries =
        {
            new Entry("ChapterOne/BlackCatCG", "台阶下的黑猫", 1, "分给黑猫的半根火腿肠，是这场相遇的开始。"),
            new Entry("ChapterOne/AlleyCG", "小巷目击", 1, "路灯照不到的地方，刀尖闪了一下。"),
            new Entry("ChapterTwo/DeskCorner", "桌角的异样", 2, "熟悉的教室里，有些细节变得不一样了。"),
            new Entry("ChapterTwo/ApplePeel", "没有断的果皮", 2, "办公室里，果皮轻轻碰到盘子。"),
            new Entry("ChapterTwo/QuizName", "写错的名字", 2, "试卷上的名字，把思绪带向另一个人。"),
            new Entry("ChapterTwo/EngagementRing", "指间的戒指", 2, "一句问话，让目光落在了那枚戒指上。"),
            new Entry("ChapterTwo/RooftopGrip", "天台边缘", 2, "矮墙边伸出的手，抓住了摇摇欲坠的瞬间。"),
            new Entry("ChapterTwo/StainedEarringCloseUp", "耳环上的红痕", 2, "桌缝里捡出的耳环，留下了一点红。"),
            new Entry("ChapterTwo/WardrobeEvidence", "衣柜里的疑问", 2, "熟悉的房间里，藏着让人不安的联想。"),
            new Entry("ChapterThree/SchoolbagEmpty", "空了的书包", 3, "打开书包的时候，才发现东西不见了。"),
            new Entry("ChapterThree/TongueOnBook", "课本上的惊吓", 3, "午休时，一道影子越过了摊开的书页。"),
            new Entry("ChapterThree/TeacherDining", "第一次做客", 3, "饭桌上的热气，暂时隔开了外面的疑问。"),
            new Entry("ChapterThree/ReturnedMoney", "归还的纸币", 3, "几张纸币落在桌上，事情却没有就此结束。"),
            new Entry("ChapterThree/DrainEarring", "排水沟的耳环", 3, "小巷的排水沟旁，又出现了一只耳环。"),
            new Entry("ChapterThree/LetterEnvelope", "未交出的信", 3, "听写册底下，压着一封还没有交出去的信。"),
            new Entry("ChapterThree/WrappedEarring", "纸包里的秘密", 3, "枕头下面的纸包，收着一个未说出口的发现。"),
            new Entry("ChapterThree/LetterOpen", "打开的情书", 3, "折痕外露出的几行字，改变了这封信的意义。"),
            new Entry("ChapterThree/FreezerPopsicles", "冰柜里的冰棍", 3, "绿豆和奶油味的冰棍，躺在冰柜里。"),
            new Entry("ChapterFour/EvidenceDesk", "交出证物", 4, "耳环和信终于被分开放在民警的桌上。"),
            new Entry("ChapterFour/BackWindowCat", "没关的窗", 4, "黑猫回头叫了一声，钻进半开的窗户。"),
            new Entry("ChapterFour/HiddenRoom", "没有门的房间", 4, "窗户是唯一的光源，也是唯一的出入口。"),
            new Entry("ChapterFour/CoveredFaces", "布下的真相", 4, "窗光照见了那块浅色的布下面藏着的秘密。"),
            new Entry("ChapterFour/WindowSketch", "画下那扇窗", 4, "把记得的事情说出来，再把那扇窗画下来。"),
            new Entry("ChapterFour/CatFinal", "又见黑猫", 4, "这一次，它没有再钻回台阶底下。")
        };

        internal static string ResourceId(string path) => string.IsNullOrEmpty(path) ? null :
            path.IndexOf('/') < 0 ? ChapterOne.Art + path : path;

        internal static Entry Find(string path)
        {
            string id = ResourceId(path);
            foreach (Entry entry in Entries)
                if (string.Equals(entry.Id, id, StringComparison.Ordinal)) return entry;
            return null;
        }
    }
}
