namespace Admin.Models
{
    public class GroupRightsViewModel
    {
       public List<GroupRight> groupRights { get; set; }
    }
    public class GroupRight
    {
        public int groupId { get; set; }
        public string groupName { get; set; }
        public List<Application> apps { get; set; }
        public string ApplicationModuleName { get; set; }
        public bool viewRights { get; set; }
        public bool editRights { get; set; }
        public bool isActive { get; set; }
    }

        public class Application
    {
        public string Name { get; set; }

    }
    
}
