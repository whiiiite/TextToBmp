-Usage:  

    tbmp -w <file_path> <text_to_encode>
  
    tbmp -r <file_path>

Options:
  
    -w, --write, write    Encode text into a BMP image file
  
    -r, --read,  read     Decode text from a BMP image file

Examples:
  
    tbmp -w ./output/image.bmp "YOUR TEXT"
  
    tbmp -r /var/tmp/image.bmp
