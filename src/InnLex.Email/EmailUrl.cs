using System.Web;

namespace InnLex.Emails
{
    public static class EmailUrl
    {
        public static string BuildUrl(
            HttpRequest request,
            string appendPath = "",
            string[]? appendParms = null,
            char joinParamChar = '/',
            bool encodeParams = true)
        {
            string baseUrl = request.Headers["Referer"].ToString();

            var tempParams = "";

            if (appendParms != null)
                foreach (var p in appendParms)
                {
                    string tempParam = encodeParams ? HttpUtility.UrlEncode(p) : p;
                    tempParams += tempParams?.Length == 0 ? tempParam : joinParamChar + tempParam;
                }

            if (baseUrl[^1].Equals('/'))
            {
                baseUrl = baseUrl.Remove(baseUrl.Length - 1);
            }

            if (!string.IsNullOrEmpty(appendPath))
            {
                if (appendPath[0].Equals('/'))
                {
                    appendPath = appendPath[1..];
                }

                if (appendPath[^1].Equals('/'))
                {
                    appendPath = appendPath.Remove(appendPath.Length - 1);
                }
            }

            var buildedUrl = baseUrl;

            buildedUrl += (baseUrl.Length == 0 ? "" : "/") + appendPath;

            buildedUrl += (buildedUrl.Length == 0 ? "" : "/") + tempParams;

            return buildedUrl;
        }
    }
}
