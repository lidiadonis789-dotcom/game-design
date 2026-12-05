using System.Collections.Generic;

namespace CountyMystery.UI
{
    internal static class StoryRoute
    {
        internal static readonly ChapterOne.Node[] Nodes = new List<ChapterOne.Node>(ChapterOne.Nodes)
        {
            ChapterTwo.ClassroomMorning,
            ChapterTwo.RestroomHelp,
            ChapterTwo.BackThroughTheAlley,
            ChapterTwo.WrongName,
            ChapterTwo.RooftopEarring,
            ChapterTwo.WalkingHome,
            ChapterThree.LunchScare,
            ChapterThree.FirstVisit,
            ChapterThree.DrainClue,
            ChapterThree.TeacherAbsent,
            ChapterThree.InfirmaryNews,
            ChapterThree.OpenedLetter,
            ChapterThree.FreezerPopsicle,
            ChapterFour.HandOverEvidence,
            ChapterFour.OpenWindow,
            ChapterFour.ReportDiscovery,
            ChapterFour.SeeTheCatAgain
        }.ToArray();

        internal static string ChapterNumber(string nodeId)
        {
            int separator = nodeId.IndexOf('-');
            return separator > 0 ? nodeId.Substring(0, separator) : nodeId;
        }

        internal static bool IsSameChapter(int first, int second) =>
            ChapterNumber(Nodes[first].Id) == ChapterNumber(Nodes[second].Id);
    }
}
