using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Admin.Models
{
    public class ChannelRosterViewModel
    {
        public int RosterID { get; set; }

        [Display(Name = "Roster Date")]
        [DataType(DataType.Date)]
        public DateTime RosterDate { get; set; }

        public List<AssignedChannel> AssignedChannels { get; set; }

        [Display(Name = "User ID")]
        public ushort UserID { get; set; }


        [Display(Name = "Assigned By")]
        public ushort? AssignedBy { get; set; }

        [Display(Name = "Transferred To")]
        public ushort? TransferredTo { get; set; }

        [Display(Name = "Transfer Reason")]
        public TransferReason TransferReason { get; set; } = TransferReason.None;

        [Display(Name = "Status")]
        public RosterStatus Status { get; set; } = RosterStatus.Assigned;


        [Display(Name = "Created On")]
        public DateTime CreateDate { get; set; }

        [Display(Name = "Edited On")]
        public DateTime? EditDate { get; set; }

        [Display(Name = "Edited By")]
        public ushort? EditID { get; set; }
    }
    public class AssignedChannel
    {
        [Display(Name = "Transaction Date")]
        [DataType(DataType.Date)]
        public DateTime TransDate { get; set; }

        [Display(Name = "Channel ID")]
        public ushort ChannelID { get; set; }

    }
    public class ChannelViewModel
    {
        public List<Channel> channels { get; set; }
        public List<User> users { get; set; }

        public List<RosterStatus> RStatus { get; set; } = Enum.GetValues(typeof(RosterStatus)).Cast<RosterStatus>().ToList();
        public List<TransferReason> TransReason { get; set; } = Enum.GetValues(typeof(TransferReason)).Cast<TransferReason>().ToList();
    }
    public class RosterInfoViewModel
    {
        public ChannelViewModel rosterdata { get; set; }
        public List<QcoRosterViewModel> qcoRosterViewModels { get; set; }
    }
    public enum TransferReason
    {
        None,
        Sick,
        EarlyExit
    }
    public class RosterTable
    {
        public string Username { get; set; }
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public List<string> Duties { get; set; }
      
    }
    public class RosterTableViewModel
    {
        public RosterInfo rosterInfo { get; set; }

        public List<RosterTable> RosterTables { get; set; }
    }
    public class RosterInfo
    {
        public string MonthTitle { get; set; }
        public bool? isPosted { get; set; }
        public bool? isClosed { get; set; }
    }
    public class RosterViewModel
    {
        public bool isPosted {  get; set; }
     
        public RosterTableViewModel rosterTableViewModel { get; set; }
      
        public List<User> QCOList { get; set; }
        public List<Channel> channels { get; set; }

    }
    public class CloneRequest
    {
        public string MonthYear { get; set; }
        public int Nothing { get; set; }
    }
    public enum RosterStatus
    {
        Assigned,
        Working,
        Completed
    }

    public class AddChannelAssignmentViewModel
    {
        public int UserId { get; set; }

        public int TransId { get; set; }
        public RosterStatus RStatus { get; set; }
        public TransferReason TransReason { get; set; }


        public List<ChannelAssigned> channelAssignments { get; set; }

    }
    public class ChannelAssigned
    {
        public int ChannelId { get; set; }
        public List<string> Dates { get; set; }
    }

    public class ChannelAssignmentViewModel
    {
        public AddUserChannelAssignmentViewModel addUserChannelAssignmentViewModel { get; set; }
        public List<ChannelRosterDisplayViewModel> channelRosterDisplayViewModel { get; set; }
    }
    public class AddUserChannelAssignmentViewModel
    {
        [Required]
        public int UserId { get; set; }
       
        public List<User> Users { get; set; } = new List<User>();
        public List<Channel> AvailableChannels { get; set; } = new List<Channel>();
        public List<ChannelAssignmentRow> ChannelRows { get; set; } = new List<ChannelAssignmentRow>();
        [Required]
        public DateTime RosterDate { get; set; }
        public int TransDateColumnsCount { get; set; } = 3;
    }

    public class ChannelAssignmentRow
    {
        [Required]
        public int ChannelId { get; set; }
        public string ChannelName { get; set; }
        public List<DateTime?> TransDates { get; set; } = new List<DateTime?>();
        public int RowIndex { get; set; }
    }
    public class ChannelRosterDisplayViewModel
    {
        public int RosterID { get; set; }
        public DateTime RosterDate { get; set; }
        public DateTime? TransDate { get; set; }
        public string UserName { get; set; }
        public string ChannelName { get; set; }
        public string AssignedByName { get; set; }
        public string TransferredToName { get; set; }
        public string TransferReason { get; set; }
        public string Status { get; set; }
    }
    public class RosterEditViewModel
    {
        public int RosterID { get; set; }
        public int? userID { get; set; }
        public string TransferReason { get; set; }
        public string Status { get; set; }
    }
    public class AddChannelViewModel
    {
        public int UserId { get; set; }
        public string channelId { get; set; }
        
    }

    public class UserChannelAssignments
    {
        public  int RecordId { get; set; }
        public int UserId { get; set; }
        public string channelId { get; set; }

    }
    public class UserChannelTransfer
    {
        public int RecordId { get; set; }
        public string Channels { get; set; }
        public string RosterDate { get; set; }
        public int TransferTo { get; set; }
        public int TransferBy { get; set; }
        public string TransferReason { get; set; }
    }
    public class RosterUploadViewModel
    {
        public string MonthYear { get; set; } // e.g. "2025-07"
        public IFormFile ExcelFile { get; set; }
    }
    public class AddChannelTransfer
    {
        public DateOnly TransferDate { get; set; }

        public string TransferReason { get; set; }

      

        public int UserId { get; set; }

        public Dictionary<int, List<int>> UserChannelMap { get; set; }
    }
    public class ChannelTransfer
    {
      

        public string Channels { get; set; }

        public DateOnly RosterDate { get; set; }

        public int TransferredTo { get; set; } 

        public int TransferredBy { get; set; } 

        public string TransferReason { get; set; } 
    }

    public class RosterSubmissionViewModel
    {
        public string MonthYear { get; set; } // "2025-08"
        public List<UserRoster> UserRosters { get; set; }
    }

    public class UserRoster
    {
        public int UserId { get; set; }
        public List<string> Duties { get; set; } // e.g., ["D", "R", "D", ...]
    }

    public class QcoRosterViewModel
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string Channel { get; set; }
        public string Department { get; set; }
        public string Time { get; set; }
        public List<string> Duties { get; set; }
    }


    public class TransferChannelViewModel
    {
        public string Channels { get; set; }
        public string TransferBy { get; set; }
        public string TransferTo { get; set; }
        public string TransferReason { get; set; }
        public string RosterDate { get; set; }
        
        
    }
    public class AssignChannelModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string ChannelIds { get; set; }
        public string ChannelNames { get; set; }
        
      

    }
    public class AssignChannelViewModel
    {
        public List<AssignChannelModel> assignChannelModels { get; set; }
        public List<Channel> channels { get; set; }
    }
  


}
