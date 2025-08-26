namespace KKESH_ROP.Helpers;

public static class OtpHelper
{
    public static string GenerateOtp(int length = 4)
    {
        var random = new Random();
        string otp = "";

        for (int i = 0; i < length; i++)
        {
            otp += random.Next(0, 10); // generates digit 0-9
        }

        return otp;
    }
}