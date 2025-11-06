using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictionaryProject
{
    internal class User
    {
        public string Username { get; set; }
        public List<string> Friends { get; private set; }

        public User(string username)
        {
            Username = username;
            Friends = new List<string>();
        }

        public bool AddFriend(string friendName)
        {
            if(Friends.Contains(friendName) == false && friendName != ""){
                Friends.Add(friendName);
                Console.WriteLine($"Person added Susscefully to the friends list: ${friendName}");
                return true;
            }
            return false;
        }

        public bool RemoveFriend(string friendName)
        {
            if (Friends.Contains(friendName))
            {
                Friends.Remove(friendName);
                Console.WriteLine($"Person removed Susscefully from the friends list: ${friendName}");
                return true;
            }
            return false;
        }

        public void PrintFriends()
        {
            Console.WriteLine($"{Username}'s friends");
            foreach (var name in Friends)
            {
                Console.WriteLine(name);
            }
        }

        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<String, List<String>> FoF = new Dictionary<String, List<string>>();
            foreach (var name in this.Friends)
            {
                if (network.ContainsKey(name))
                {
                    FoF.TryAdd(name, network[name].Friends);
                }
            }
            return FoF;

        }







    }
}
