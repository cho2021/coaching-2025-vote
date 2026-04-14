using System;
using System.Collections.Specialized;
using System.Text;
using System.Security.Cryptography;
using System.Xml;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AwsUtil
{
    public interface CloudFrontRequestURL
    {
        /// StreamingAssetsだとばれすぎるのでソースに持たせてみる
        const string STR_POLICY = "{\"Statement\":[{\"Resource\":\"RESOURCE\",\"Condition\":{\"DateLessThan\":{\"AWS:EpochTime\":EXPIRES}}}]}";
        const string PRIVATE_KEY_XML = "<RSAKeyValue><Modulus>sev5GWjI9x3Wa66HCXUSIUIBykMKTHEpTLgqhV/7ShXYnvfc6wf/6pkkdhj5JWlb6dhtEcucTHjzh3MbqHikRogsuYeOJc2ejpmG7yNTc1QVzp3p2J3ioj+zXnp6rhX9Aj4wilYSghW8apTBpiv9ahO7pdUnCWCzQyItZRUxdQkS6o6exSTE3ZBCXZFwhb719W/IWxVSNDVGPFWAiUbDMcseVwcCRxT+wdsQ+kETk5g5xQI8624kRxfCJ0VQi4KtphGoWK6BOTD+NRsFy2hDeU68Pd49oyAU58LSMmDf1ZI2FBK3JidSrKm6Bhvkbt386z3cn5ekrV8NNzxGdlHyLQ==</Modulus><Exponent>AQAB</Exponent><P>yshvoUxkI+kV1UZWtCH1DIkGVvagTR0LHd22ekArKC3pCZT2UxmOlY5RknxfmYdmPwemcQXeQtMQgSjanjVrEXDfohLqXGiqC1yrWUed0XAmV5lwKuaOgLmgCqizf5jcUKCaq6Pt9Yzn5vbutxToTeqRA1UlRUdXufVHpQWyelc=</P><Q>4J1J2ffNIETHsTD41V5qs4cnQswKB2lJEa3NtfhMD5P90S5i5MYK0wlL4YI8omTvpBYXi4PvzBbH38yfmryqaofJws68xtmImrpzlR+vFwmul0Z6FWXnbx7PloiNQ9nnEw+N6mLr+0Td0H7LwiE2MRD0+ckErrai+ALM7WPYbRs=</Q><DP>b+zz2Ha+qyeC+oXpY2F+zR1wl11nG0kVkrWGe7GhYHr+rmA/GZz4m0nDcnQdnDMk11NUpfuUMxQmfvPavwpC/4xqkx2Xp8vJV54doZiq3iflseIqDDPXoetTD68P7DSmHgaXeHdx51+PvGa9WeY7Vo5K3ikH+lYncKeWlNoxKd8=</DP><DQ>ceDtD3imZETa5chJcIxVFr5gNmqSbx1/MVpoIGlJzuAeYI7fDtQlqsdc1HGeYktAgHW+7DoxOs0V+y6YgPBEioxby8vbRAoIS0Ja1XFh6RE8lm/h97VZuCnr34tN6+evUyegsQQEVrmcqFeQ4NTLz+aj/XxgRmBMkeeBlJ35nZ8=</DQ><InverseQ>o3VAmlM0eUFSAuTPVRjocCDG4mxbB6Y6f4XMfs35LtVX5E37MhHmldOMmfmcgE+JEOhCptSNAw/RGsXVVZ0Ls5MHPGxpTHRHv+OM2MfezAGw1tz4f7uBknKxCz2XUyDqkbyd2fiT4VNPI37YjEwh4mOtYCMrEe00cu9y5YPCXVo=</InverseQ><D>TNqmhkBKFtyPo4IHGKG2TCFsDod46l4zPc2LqIM2U+Et6jUc+3VAKYEvS8grzuo85r0zF+3AvRO99jNVric2prTpxNZ2I4Q3Sles/p1ezcFzjgWOXqCMphMoEtaLKamb2Z0tcIQPiJuFAPDy2SnFVE3jz5VMQHPB22zm+PP3ohqpr6o1pN0KKFrnaWXsOdjPuhEleXc1zyccmxI/RDjyfUm3mxIGDT9INUTaC6U/9iLktWn4+XKh596ZyF12+zI8tDAGfGL1RtzFCWa8X+SlIRfnCv963jWuvnjsARVyzYeTP8+BsTjG3TuClAVQwHmPF75wUEMmgAy0kYo/7wkHbQ==</D></RSAKeyValue>";

        //public static void Main(string[] args)
        //{
        //    string privateUrlCanned = CreateCannedPrivateURL(args[1], args[2], args[3],
        //        args[4], args[5], args[6]);
        //// args[] 0-thisMethod, 1-resourceUrl, 2-seconds-minutes-hours-days to expiration, 
        //// 3-numberOfargs[2], 4-pathToPolicyStmt, 5-pathToPrivateKey, 6-privateKeyId
        //DebugLogger.Log("Private URL:\n" + privateUrlCanned + "\n");
        //}
        public static string CreateURL(string url)
        {
            //1分有効URL
            string privateUrlCanned = privateUrlCanned = CreateCannedPrivateURL(
                url,
                "minutes",
                "1",
                //Application.streamingAssetsPath + "/CannedPolicy.txt",
                //Application.streamingAssetsPath + "/private_key.xml",
                "K1YICFFXC6SA3K");
#if SB
            Debug.Log("CloudFront Private URL:\n" + privateUrlCanned + "\n\n");
#endif

            return privateUrlCanned;
        }



        public static string ToUrlSafeBase64String(byte[] bytes)
        {
            return System.Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('=', '_')
                .Replace('/', '~');
        }

        public static string CreateCannedPrivateURL(string urlString,
            string durationUnits, string durationNumber, 
            //string pathToPolicyStmnt, string pathToPrivateKey, 
            string privateKeyId)
        {
            // args[] 0-thisMethod, 1-resourceUrl, 2-seconds-minutes-hours-days 
            // to expiration, 3-numberOfPreviousUnits, 4-pathToPolicyStmnt, 
            // 5-pathToPrivateKey, 6-PrivateKeyId

            TimeSpan timeSpanInterval = GetDuration(durationUnits, durationNumber);

            // Create the policy statement.
            string strPolicy = CreatePolicyStatement(
                //pathToPolicyStmnt,
                urlString,
                DateTime.Now,
                DateTime.Now.Add(timeSpanInterval),
                "0.0.0.0/0");
            if ("Error!" == strPolicy) return "Invalid time frame." +
                "Start time cannot be greater than end time.";

            //DebugLogger.Log("strPolicy " + strPolicy);

            // Copy the expiration time defined by policy statement.
            string strExpiration = CopyExpirationTimeFromPolicy(strPolicy);

            // Read the policy into a byte buffer.
            byte[] bufferPolicy = Encoding.ASCII.GetBytes(strPolicy);

            // Initialize the SHA1CryptoServiceProvider object and hash the policy data.
            using (SHA1CryptoServiceProvider
                cryptoSHA1 = new SHA1CryptoServiceProvider())
            {
                bufferPolicy = cryptoSHA1.ComputeHash(bufferPolicy);

                // Initialize the RSACryptoServiceProvider object.
                RSACryptoServiceProvider providerRSA = new RSACryptoServiceProvider();
                //XmlDocument xmlPrivateKey = new XmlDocument();

                // Load PrivateKey.xml, which you created by converting your 
                // .pem file to the XML format that the .NET framework uses.  
                // Several tools are available. 
                //xmlPrivateKey.Load(pathToPrivateKey);

                // Format the RSACryptoServiceProvider providerRSA and 
                // create the signature.
                //providerRSA.FromXmlString(xmlPrivateKey.InnerXml);
                providerRSA.FromXmlString(PRIVATE_KEY_XML);
                RSAPKCS1SignatureFormatter rsaFormatter =
                    new RSAPKCS1SignatureFormatter(providerRSA);
                rsaFormatter.SetHashAlgorithm("SHA1");
                byte[] signedPolicyHash = rsaFormatter.CreateSignature(bufferPolicy);

                // Convert the signed policy to URL-safe base64 encoding and 
                // replace unsafe characters + = / with the safe characters - _ ~
                string strSignedPolicy = ToUrlSafeBase64String(signedPolicyHash);

                // Concatenate the URL, the timestamp, the signature, 
                // and the key pair ID to form the signed URL.
                return urlString +
                    "?Expires=" +
                    strExpiration +
                    "&Signature=" +
                    strSignedPolicy +
                    "&Key-Pair-Id=" +
                    privateKeyId;
            }
        }

        public static TimeSpan GetDuration(string units, string numUnits)
        {
            TimeSpan timeSpanInterval = new TimeSpan();
            switch (units)
            {
                case "seconds":
                    timeSpanInterval = new TimeSpan(0, 0, 0, int.Parse(numUnits));
                    break;
                case "minutes":
                    timeSpanInterval = new TimeSpan(0, 0, int.Parse(numUnits), 0);
                    break;
                case "hours":
                    timeSpanInterval = new TimeSpan(0, int.Parse(numUnits), 0, 0);
                    break;
                case "days":
                    timeSpanInterval = new TimeSpan(int.Parse(numUnits), 0, 0, 0);
                    break;
                default:
                    Console.WriteLine("Invalid time units; use seconds, minutes, hours, or days");
                    break;
            }
            return timeSpanInterval;
        }
        //public static string CreatePolicyStatement(string policyStmnt, string resourceUrl, DateTime startTime, DateTime endTime, string ipAddress)
        public static string CreatePolicyStatement(string resourceUrl, DateTime startTime, DateTime endTime, string ipAddress)
        {
            //// Create the policy statement.
            //FileStream streamPolicy = new FileStream(policyStmnt, FileMode.Open, FileAccess.Read);
            //using (StreamReader reader = new StreamReader(streamPolicy))
            //{
            //    string strPolicy = reader.ReadToEnd();

            //    TimeSpan startTimeSpanFromNow = (startTime - DateTime.Now);
            //    TimeSpan endTimeSpanFromNow = (endTime - DateTime.Now);
            //    TimeSpan intervalStart =
            //        (DateTime.UtcNow.Add(startTimeSpanFromNow)) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            //    TimeSpan intervalEnd =
            //        (DateTime.UtcNow.Add(endTimeSpanFromNow)) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            //    int startTimestamp = (int)intervalStart.TotalSeconds; // START_TIME
            //    int endTimestamp = (int)intervalEnd.TotalSeconds;  // END_TIME

            //    if (startTimestamp > endTimestamp)
            //        return "Error!";

            //    // Replace variables in the policy statement.
            //    strPolicy = strPolicy.Replace("RESOURCE", resourceUrl);
            //    strPolicy = strPolicy.Replace("START_TIME", startTimestamp.ToString());
            //    strPolicy = strPolicy.Replace("END_TIME", endTimestamp.ToString());
            //    strPolicy = strPolicy.Replace("IP_ADDRESS", ipAddress);
            //    strPolicy = strPolicy.Replace("EXPIRES", endTimestamp.ToString());
            //    return strPolicy;
            //}

            // Create the policy statement.
            string strPolicy = STR_POLICY;

            TimeSpan startTimeSpanFromNow = (startTime - DateTime.Now);
            TimeSpan endTimeSpanFromNow = (endTime - DateTime.Now);
            TimeSpan intervalStart =
                (DateTime.UtcNow.Add(startTimeSpanFromNow)) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan intervalEnd =
                (DateTime.UtcNow.Add(endTimeSpanFromNow)) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            int startTimestamp = (int)intervalStart.TotalSeconds; // START_TIME
            int endTimestamp = (int)intervalEnd.TotalSeconds;  // END_TIME

            if (startTimestamp > endTimestamp)
                return "Error!";

            // Replace variables in the policy statement.
            strPolicy = strPolicy.Replace("RESOURCE", resourceUrl);
            strPolicy = strPolicy.Replace("START_TIME", startTimestamp.ToString());
            strPolicy = strPolicy.Replace("END_TIME", endTimestamp.ToString());
            strPolicy = strPolicy.Replace("IP_ADDRESS", ipAddress);
            strPolicy = strPolicy.Replace("EXPIRES", endTimestamp.ToString());
            return strPolicy;
        }
        public static string CopyExpirationTimeFromPolicy(string policyStatement)
        {
            int startExpiration = policyStatement.IndexOf("EpochTime");
            string strExpirationRough = policyStatement.Substring(startExpiration + "EpochTime".Length);
            char[] digits = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            List<char> listDigits = new List<char>(digits);
            StringBuilder buildExpiration = new StringBuilder(20);
            foreach (char c in strExpirationRough)
            {
                if (listDigits.Contains(c))
                    buildExpiration.Append(c);
            }
            return buildExpiration.ToString();
        }
    }
}
