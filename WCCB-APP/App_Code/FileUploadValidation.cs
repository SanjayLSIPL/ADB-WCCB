using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using FSSAI_ImportLogin;

/// <summary>
/// Summary description for FileUploadValidation
/// </summary>
public class FileUploadValidation
{
    public FileUploadValidation()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public bool IsValidMimeType(string filename)
    {

        bool flag = false;
        string ext = Path.GetExtension(Path.GetFileName(filename));
        string MIME = GetMimeFromFile(filename);
        MIME = MIME.ToLower();
        switch (ext)
        {
            case ".pdf":

                if (MIME == "application/pdf")
                {
                    flag = true;

                }
                else if (MIME == "application/octet-stream")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".png":

                if (MIME == "image/x-png")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".jpeg":

                if (MIME == "image/jpeg")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".pjpeg":

                if (MIME == "image/pjpeg")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".jpg":

                if (MIME == "image/pjpeg")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".bmp":

                if (MIME == "image/bmp")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".gif":

                if (MIME == "image/gif")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".tiff":

                if (MIME == "image/tiff")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
            case ".txt":

                if (MIME == "application/octet-stream")
                {
                    flag = true;

                }
                else
                {
                    flag = false;

                }
                break;
        }



        //if (MIME == "application/pdf" || MIME == "image/jpeg" || MIME == "image/pjpeg" || MIME == "image/bmp" || MIME == "image/gif" || MIME == "image/tiff" || MIME == "image/x-png" || MIME == "application/octet-stream")
        //{
        //    flag = true;

        //}
        //else
        //{


        //}
        return flag;
    }

    public static string GetMimeFromFile(string filename)
    {

        if (!File.Exists(filename))
            throw new FileNotFoundException(filename + " not found");

        const int maxContent = 256;

        var buffer = new byte[maxContent];
        using (var fs = new FileStream(filename, FileMode.Open))
        {
            if (fs.Length >= maxContent)
                fs.Read(buffer, 0, maxContent);
            else
                fs.Read(buffer, 0, (int)fs.Length);
        }

        var mimeTypePtr = IntPtr.Zero;
        try
        {
            var result = FindMimeFromData(IntPtr.Zero, null, buffer, maxContent, null, 0, out mimeTypePtr, 0);
            if (result != 0)
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
                throw Marshal.GetExceptionForHR(result);
            }

            var mime = Marshal.PtrToStringUni(mimeTypePtr);
            Marshal.FreeCoTaskMem(mimeTypePtr);
            return mime;
        }
        catch (Exception e)
        {
            if (mimeTypePtr != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
            }
            return "unknown/unknown";
        }
    }

    [DllImport("urlmon.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = false)]
    private static extern int FindMimeFromData(IntPtr pBC,
        [MarshalAs(UnmanagedType.LPWStr)] string pwzUrl,
        [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I1, SizeParamIndex = 3)] byte[] pBuffer,
        int cbSize,
        [MarshalAs(UnmanagedType.LPWStr)] string pwzMimeProposed,
        int dwMimeFlags,
        out IntPtr ppwzMimeOut,
        int dwReserved);



}