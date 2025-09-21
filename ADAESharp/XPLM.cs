
using System.Runtime.InteropServices;
using static ADAESharp.MyDataRefs;
using System.Text;

namespace ADAESharp
{
    public class XPLM
    {
        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr XPLMFindDataRef(string dataRefName);

        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern int XPLMGetDatai(IntPtr dataRef);

        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern float XPLMGetDataf(IntPtr dataRef);

        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern int XPLMGetDatab(nint dataRef, byte[] outValue, int offset, int maxLength);


        // Integer setter
        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern void XPLMSetDatai(IntPtr dataRef, int value);

        // Float setter
        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern void XPLMSetDataf(IntPtr dataRef, float value);

        // Double setter
        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern void XPLMSetDatad(IntPtr dataRef, double value);

        // Integer array setter
        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern int XPLMSetDatavi(
            IntPtr dataRef,
            int[] values,
            int offset,
            int count
        );

        // Float array setter
        [DllImport("XPLM_64", CallingConvention = CallingConvention.Cdecl)]
        public static extern int XPLMSetDatavf(
            IntPtr dataRef,
            float[] values,
            int offset,
            int count
        );


        public class Helpers
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="refs"></param>
            /// <returns></returns>
            public static bool AllValid(params nint?[] refs) => refs.All(r => r.HasValue && r.Value != IntPtr.Zero);

            /// <summary>
            /// 
            /// </summary>
            /// <param name="dataRef"></param>
            /// <param name="maxLength"></param>
            /// <returns></returns>
            public static string? GetStringValue(IntPtr dataRef, int maxLength = 260)
            {
                if (dataRef == IntPtr.Zero)
                    return null;

                var handle = dataRef;
                var buffer = new byte[maxLength];
                int len = XPLMGetDatab(handle, buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(buffer, 0, len).TrimEnd('\0');
            }
        }
    }
}
