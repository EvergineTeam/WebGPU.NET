namespace HelloTriangleWasm
{
    public unsafe static class Helpers
    {
        public static char* ToPointer(this string text)
        {
            return (char*)System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(text);
        }

        public static Evergine.Bindings.WebGPU.WGPUStringView ToStringView(this string text)
        {
            return new Evergine.Bindings.WebGPU.WGPUStringView()
            {
                data = (char*)System.Runtime.InteropServices.Marshal.StringToCoTaskMemUTF8(text),
                length = (uint)System.Text.Encoding.UTF8.GetByteCount(text),
            };
        }
    }
}
