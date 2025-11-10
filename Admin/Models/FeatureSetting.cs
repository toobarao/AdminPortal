using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Admin.Models
{
    public class ChannelConfigViewModel {
        public List<ChannelConfig> ChannelConfig {get;set;}
        public List<WorkStation> WorkstationList { get; set; }
        public List<ChannelFamily> ChannelFamilyList { get; set; }
        public List<ChannelNetwork> ChannelNetworkList { get; set; }
        public List<ChannelType> ChannelTypeList { get; set; }

    }


    public class ChannelConfig
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Channel name is required.")]
        public string Name { get; set; }

        public bool isActive { get; set; }
        public bool isBackup { get; set; }
        public bool isFeatures { get; set; }
        public bool isFTP { get; set; }
        public bool isProduction { get; set; }
        public bool isRedundant { get; set; }
        public bool isFeatureArchive { get; set; }
        public bool isML { get; set; }

        [Required(ErrorMessage = "Recording path is required.")]
        public string recordingPath { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Workstation is required.")]
        public int workstationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Channel Type is required.")]
        public int channelTypeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Channel Family is required.")]
        public int channelFamilyId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Channel Network is required.")]
       
        public int channelNetworkId { get; set; }
    }
    public class FeatureSettingViewModel
    {
        public List<WorkStation> workStationsList { get; set; }
        public List<FeatureSetting> FeatureSetting { get; set; }
    }

    public class FeatureSetting
    {
        public int Id { get; set; }

       
        [ValidateNever]
        public WorkStation workstation { get; set; }
        [Required(ErrorMessage = "Workstation is required")]
        public int workstationId { get; set; }

        [Required(ErrorMessage = "Folder is required")]
       
        public string Folder { get; set; }

        [Required(ErrorMessage = "Path is required")]
       
        public string Path { get; set; }
    }

    public class FTPSetting
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "FTP Address is required")]
        public string FTPAddress { get; set; }

        [Required(ErrorMessage = "Folder is required")]
        public string Folder { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
