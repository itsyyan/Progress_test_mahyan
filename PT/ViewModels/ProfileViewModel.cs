using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PT.Models;
using System.Collections.ObjectModel;

namespace PT.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        [ObservableProperty]
        private Profile profile;

        public ProfileViewModel()
        {
            LoadMockData();
        }

        private void LoadMockData()
        {
            Profile = new Profile
            {
                Name = "Jungkook Jeon",
                Desc = "Members of BTS\nAccount managed by @bighit_ent\nFree Jungkook Golden Jewellery",
                Bio = "Jeon Jung-kook (Korean: 전정국; born September 1, 1997), known mononymously as Jungkook, is a South Korean singer.",
                ProfileImage = "owner1.png", // Placeholder, will need a real image or use the bot
                PostsCount = 9,
                FollowersCount = "588M",
                NetWorth = "$22.6B",
                Stories = new List<Story>
                {
                    new Story { Title = "Single#1", Image = "image1.png" },
                    new Story { Title = "Single#2", Image = "image2.png" },
                    new Story { Title = "Single#3", Image = "image3.png" },
                    new Story { Title = "Single#4", Image = "image4.png" }
                },
                Posts = new List<Post>
                {
                    new Post { Image = "image5.png" },
                    new Post { Image = "image6.png" },
                    new Post { Image = "image7.png" },
                    new Post { Image = "image8.png" },
                    new Post { Image = "image9.png" },
                    new Post { Image = "image10.png" },
                    new Post { Image = "image1.png" },
                    new Post { Image = "image2.png" },
                    new Post { Image = "image3.png" }
                }
            };
        }
    }
}
