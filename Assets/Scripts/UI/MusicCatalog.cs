using System;
using System.Collections.Generic;
using Theme = CountyMystery.UI.BackgroundMusic.Theme;

namespace CountyMystery.UI
{
    internal static class MusicCatalog
    {
        internal sealed class Entry
        {
            internal readonly Theme Theme;
            internal readonly string Resource, Title;
            internal readonly float Gain;

            internal Entry(Theme theme, string resource, string title, float gain)
            {
                Theme = theme;
                Resource = "Audio/Bgm/" + resource;
                Title = title;
                Gain = gain;
            }
        }

        internal static readonly Entry[] Entries =
        {
            new Entry(Theme.Menu, "StationTide", "潮汐车站", .42f),
            new Entry(Theme.Memories, "PaperMemories", "纸页里的回忆", .38f),
            new Entry(Theme.Mystery, "QuietClues", "线索之间", .32f),
            new Entry(Theme.Daily, "AfterSchool", "放学后的风", .37f),
            new Entry(Theme.Cat, "CatFootsteps", "黑猫的脚步", .35f),
            new Entry(Theme.Suspense, "LanternShadows", "路灯照不到的地方", .30f),
            new Entry(Theme.Chase, "NightRun", "夜路奔逃", .34f),
            new Entry(Theme.Home, "EmptyHome", "空屋里的钟", .30f),
            new Entry(Theme.School, "ChalkAndSunlight", "粉笔与阳光", .35f),
            new Entry(Theme.Ghost, "UnseenWhispers", "看不见的低语", .28f),
            new Entry(Theme.Danger, "RoofEdge", "天台边缘", .32f),
            new Entry(Theme.Letter, "UnsentLetter", "未寄出的信", .36f),
            new Entry(Theme.Revelation, "BehindTheWindow", "窗后的真相", .29f),
            new Entry(Theme.Ending, "TomorrowAgain", "也许是完美的明天", .40f),
            new Entry(Theme.Arrival, "GlassStation", "玻璃站台", .35f)
        };

        internal static Entry Get(Theme theme)
        {
            foreach (Entry entry in Entries) if (entry.Theme == theme) return entry;
            return null;
        }

        internal static readonly Dictionary<string, Theme> NodeThemes = new Dictionary<string, Theme>(StringComparer.Ordinal)
        {
            { "1-1", Theme.Daily }, { "1-2", Theme.Suspense }, { "1-3", Theme.Mystery },
            { "2-1", Theme.School }, { "2-2", Theme.Ghost }, { "2-3", Theme.School },
            { "2-4", Theme.School }, { "2-5", Theme.Danger }, { "2-6", Theme.Daily },
            { "3-1", Theme.School }, { "3-2", Theme.Daily }, { "3-3", Theme.Mystery },
            { "3-4", Theme.School }, { "3-5", Theme.Suspense }, { "3-6", Theme.Letter }, { "3-7", Theme.Daily },
            { "4-1", Theme.Mystery }, { "4-2", Theme.Suspense }, { "4-3", Theme.Mystery }, { "4-4", Theme.Ending }
        };

        private static readonly Dictionary<string, Theme> IllustrationThemes = new Dictionary<string, Theme>(StringComparer.Ordinal)
        {
            { "ChapterOne/Park", Theme.Daily }, { "ChapterOne/BlackCatCG", Theme.Cat },
            { "ChapterOne/AlleyMouth", Theme.Suspense }, { "ChapterOne/AlleyCG", Theme.Suspense },
            { "ChapterOne/ShopStreetNight", Theme.Suspense }, { "ChapterOne/PoliceOffice", Theme.Mystery },
            { "ChapterOne/HomeFoyer", Theme.Home }, { "ChapterOne/Bedroom", Theme.Home },
            { "ChapterTwo/HomeFoyerLit", Theme.Home }, { "ChapterTwo/FatherBedroom", Theme.Home },
            { "ChapterTwo/WardrobeEvidence", Theme.Suspense }, { "ChapterTwo/PoliceTapeAlley", Theme.Suspense },
            { "ChapterTwo/SchoolRoof", Theme.Danger }, { "ChapterTwo/RooftopGrip", Theme.Danger },
            { "ChapterTwo/RoofStairs", Theme.Danger }, { "ChapterTwo/FacultyOffice", Theme.Mystery },
            { "ChapterTwo/DeskCorner", Theme.Mystery }, { "ChapterTwo/ApplePeel", Theme.Mystery },
            { "ChapterTwo/QuizName", Theme.Mystery }, { "ChapterTwo/EngagementRing", Theme.Letter },
            { "ChapterTwo/StainedEarringCloseUp", Theme.Mystery }, { "ChapterThree/SchoolbagEmpty", Theme.Mystery },
            { "ChapterThree/TongueOnBook", Theme.Ghost }, { "ChapterThree/ReturnedMoney", Theme.Mystery },
            { "ChapterThree/DrainEarring", Theme.Mystery }, { "ChapterThree/AlleyDayDrain", Theme.Mystery },
            { "ChapterThree/LetterEnvelope", Theme.Letter }, { "ChapterThree/LetterOpen", Theme.Letter },
            { "ChapterThree/WrappedEarring", Theme.Letter }, { "ChapterThree/NewsPortrait", Theme.Suspense },
            { "ChapterThree/TeacherHome", Theme.Daily }, { "ChapterThree/TeacherDining", Theme.Daily },
            { "ChapterThree/FreezerPopsicles", Theme.Daily }, { "ChapterFour/BedroomMorning", Theme.Home },
            { "ChapterFour/HomeBreakfast", Theme.Daily }, { "ChapterFour/PoliceOfficeDay", Theme.Mystery },
            { "ChapterFour/EvidenceDesk", Theme.Mystery }, { "ChapterFour/PoliceEntrance", Theme.Mystery },
            { "ChapterFour/PoliceHall", Theme.Mystery }, { "ChapterFour/WindowSketch", Theme.Letter },
            { "ChapterFour/TeacherDoor", Theme.Suspense }, { "ChapterFour/BackWindowCat", Theme.Cat },
            { "ChapterFour/HiddenRoom", Theme.Revelation }, { "ChapterFour/CoveredFaces", Theme.Revelation }
        };

        internal static Theme ForStory(ChapterOne.Node node, ChapterOne.Shot shot, ChapterOne.Beat beat)
        {
            if (beat.Voice == ChapterOne.Voice.EndingTitle || node.Id == "4-4") return Theme.Ending;
            // Keep the dramatic cue through black-screen narration, rather than changing it on every line.
            if (shot.Background == null)
            {
                int index = Array.IndexOf(node.Shots, shot);
                for (int i = index - 1; i >= 0; i--)
                    if (node.Shots[i].Background != null) return ForShot(node, node.Shots[i]);
            }
            return ForShot(node, shot);
        }

        private static Theme ForShot(ChapterOne.Node node, ChapterOne.Shot shot)
        {
            foreach (ChapterOne.Beat line in shot.Beats)
                if (line.Motion == ChapterOne.Motion.Run || line.Sound == "Chase") return Theme.Chase;
            string background = shot.Background;
            if (background != null && background.IndexOf('/') < 0) background = ChapterOne.Art + background;
            if (background != null && IllustrationThemes.TryGetValue(background, out Theme illustration)) return illustration;
            string portrait = shot.RightPortrait ?? "";
            if (portrait.IndexOf("Ghost", StringComparison.Ordinal) >= 0 ||
                portrait.IndexOf("LongTongue", StringComparison.Ordinal) >= 0) return Theme.Ghost;
            if (background != null && (background.IndexOf("Classroom", StringComparison.Ordinal) >= 0 ||
                background.IndexOf("SchoolYard", StringComparison.Ordinal) >= 0 ||
                background.IndexOf("SchoolBreakfast", StringComparison.Ordinal) >= 0)) return Theme.School;
            return NodeThemes.TryGetValue(node.Id, out Theme theme) ? theme : Theme.Mystery;
        }
    }
}
