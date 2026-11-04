using GymManagement.DAL.Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Data.Models
{
    public class Trainer: GymUser
    {
        //HiredDate = CreatedAt from BaseEntity

        public Specialty Specialty { get; set; }
        #region Relationships
        public ICollection<Session> Sessions { get; set; }=default!;
        #endregion
    }
}
