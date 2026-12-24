using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PoultryMonitoringSystem.Infrastructure.Models;

public partial class Sensor
    {
        public int SensorId { get; set; }
        public int DeviceId { get; set; }
        public string SensorCode { get; set; }
        public string SensorType { get; set; }
        public string LocationDescription { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Device Device { get; set; }
    }

