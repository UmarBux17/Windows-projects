using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    public class Issues
    {

        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        // Store file data (can be an image or other document)
        public byte[] Attachment { get; set; }

        public string FileType { get; set; }  // To track whether it's an image or a document

        // Optional method to handle conversion of images
        public void SetImage(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, img.RawFormat);
                Attachment = ms.ToArray();
            }
        }
    }
}
