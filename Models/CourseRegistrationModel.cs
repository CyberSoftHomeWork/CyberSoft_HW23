namespace CyberSoftHW_23.Models;

using System;
using System.ComponentModel.DataAnnotations;

public enum StudyMode
{
    Online,
    Offline
}

public class CourseRegistration : CustomerContactModel
{
    [Required(ErrorMessage = "Mode is required")]
    public StudyMode? Mode { get; set; }

    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    public DateTime? PreferredStartDate { get; set; }

}