using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("How to Build a Gaming PC", "TechWorld", 720);
        video1.AddComment(new Comment("John", "This helped me build my first PC!"));
        video1.AddComment(new Comment("Alex", "Great tutorial."));
        video1.AddComment(new Comment("Sarah", "What graphics card would you recommend?"));
        video1.AddComment(new Comment("Mike", "Very helpful, thanks!"));

        Video video2 = new Video("Top 10 Minecraft Builds", "BlockMaster", 950);
        video2.AddComment(new Comment("Chris", "I want to build number 3!"));
        video2.AddComment(new Comment("James", "These builds are amazing."));
        video2.AddComment(new Comment("Emily", "You should make another video."));
        video2.AddComment(new Comment("Ryan", "I love Minecraft!"));

        Video video3 = new Video("How to Make Homemade Pizza", "CookingWithSam", 600);
        video3.AddComment(new Comment("Jessica", "I tried this recipe and loved it."));
        video3.AddComment(new Comment("David", "Can I use whole wheat flour?"));
        video3.AddComment(new Comment("Ashley", "Looks delicious!"));

        Video video4 = new Video("Beginner C# Programming", "CodeAcademy", 1100);
        video4.AddComment(new Comment("Daniel", "This made classes much easier to understand."));
        video4.AddComment(new Comment("Emma", "Great explanation!"));
        video4.AddComment(new Comment("Tyler", "Can you make a video about inheritance?"));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        foreach(Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    }
}