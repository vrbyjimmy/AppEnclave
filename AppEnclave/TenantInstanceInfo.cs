using System;
using System.Collections.Generic;
using System.Text;

namespace AppEnclave
{
    public class TenantInstanceInfo
    {
        public TenantInstance Instance { get; set; } = null!;
        public string Key { get; set; } = null!;
    }
}
