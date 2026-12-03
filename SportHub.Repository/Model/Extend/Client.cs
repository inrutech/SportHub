namespace SportHub.Repository.Model;

using System.ComponentModel.DataAnnotations;

public partial class Client
{
    [Timestamp] public uint _version { get; set; }
}