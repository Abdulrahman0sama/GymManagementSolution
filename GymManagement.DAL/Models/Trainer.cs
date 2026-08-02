using GymManagement.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Models
{
    public class Trainer: GymUser
    {
        //HiredDate = CreatedAt from BaseEntity

        public Specialty Specialty { get; set; }
    }
}
