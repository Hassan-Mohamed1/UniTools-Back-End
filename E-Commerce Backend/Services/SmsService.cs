using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace E_Commerce_Backend.Services
{
    public class SmsService
    {
        private readonly string accountSid = "ACc1dcd28b297dc74151c0eeb57c259198";
        private readonly string authToken = "0f1856d5340fb2cb830d9a8c8a86d37e";
        private readonly string fromNumber = "+16362181885"; // رقم Twilio

        public SmsService()
        {
            TwilioClient.Init(accountSid, authToken);
        }

        public string SendOtp(string phoneNumber, string otp)
        {
            return $"[TEST] OTP for {phoneNumber}: {otp}";           
            //MessageResource.Create(
            //    body: $"Your reset password code is: {otp}",
            //    from: new PhoneNumber(fromNumber),
            //    to: new PhoneNumber(phoneNumber)
            //);
        }
    }
}
