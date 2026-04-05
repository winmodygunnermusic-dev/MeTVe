using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace VirtualTvPlatform
{
    public static class JsonUtil
    {
        public static string Serialize(object value)
        {
            var serializer = CreateSerializer();
            return serializer.Serialize(value);
        }

        public static T Deserialize<T>(string json)
        {
            var serializer = CreateSerializer();
            return serializer.Deserialize<T>(json);
        }

        public static void WriteJson(HttpContext context, object value)
        {
            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Write(Serialize(value));
        }

        public static string ReadRequestBody(HttpContext context)
        {
            if (context == null || context.Request == null || context.Request.InputStream == null)
            {
                return string.Empty;
            }

            context.Request.InputStream.Position = 0;
            using (var reader = new StreamReader(context.Request.InputStream))
            {
                return reader.ReadToEnd();
            }
        }

        private static JavaScriptSerializer CreateSerializer()
        {
            return new JavaScriptSerializer
            {
                MaxJsonLength = Int32.MaxValue,
                RecursionLimit = 128
            };
        }
    }
}
