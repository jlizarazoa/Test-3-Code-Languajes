using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language.Message
{
    public class MessageInGerman : Interface.IMessage
    {
        public string Description
        {
            get { return "German"; }
        }
        public string Message
        {
            get { return "Hallo"; }
        } 
    }
}
