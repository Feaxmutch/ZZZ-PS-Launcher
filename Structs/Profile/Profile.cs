namespace ZZZ_PS_Launcher
{
    public struct Profile
    {
        public Profile(string name, Patches patches, string serverBranch, string zigArgument)
        {
            Name = name;
            Patches = patches;
            ServerBranch = serverBranch;
            ZigArgument = zigArgument;
        }

        public Profile(Profile profile) : this(profile.Name, profile.Patches, profile.ServerBranch, profile.ZigArgument) { }

        public Profile() : this(string.Empty, new Patches(), string.Empty, string.Empty) { }

        public string Name { get; set; }

        public string ServerBranch { get; set; }

        public string ZigArgument { get; set; }

        public Patches Patches { get; set; }
    }
}
