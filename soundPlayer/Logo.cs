using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soundPlayer
{
    public class Logo
    {
        //constructor
        public Logo()
        {
            //get full path of the image (copied to output directory)
            string full_path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.jpg");

            //load and resize the image
            Bitmap image = new Bitmap(full_path);
            image = new Bitmap(image, new Size(210, 200));

            //nested for loop - outer loop for height, inner for width
            for (int height = 0; height < image.Height; height++)
            {
                //inner loop for width
                for (int width = 0; width < image.Width; width++)
                {
                    //get pixel color and calculate average brightness
                    Color pixelColor = image.GetPixel(width, height);
                    int color = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;

                    //map brightness to ascii character
                    char ascii_design = color > 200 ? '.' : color > 150 ? '*' : color > 100 ? 'O' : color > 50 ? '#' : '@';

                    Console.Write(ascii_design); //output the character
                }//end of inner loop

                Console.WriteLine(); //move to next line after each row
            }//end of outer loop
        }
    }
}