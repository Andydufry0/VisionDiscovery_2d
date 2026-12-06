using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Vision_Discovery
{
    internal class SystemDll
    {
        //----------------------------手眼标定-------------------------------------------------------------------------------------------------------
        [DllImport("System37.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "CameraCalibration", CharSet = CharSet.Auto)]
        public static extern void CameraCalibration([MarshalAs(UnmanagedType.LPStr)] string ImagesFilePath, [MarshalAs(UnmanagedType.LPStr)] string CamCalibPath, int boardSizeWidth, int boardSizeHeight, float squareSize);

        [DllImport("System37.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "RemovalDistortionImage", CharSet = CharSet.Auto)]
        public static extern void RemovalDistortionImage(IntPtr Img, IntPtr restImg);

        [DllImport("System37.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "RemoveImgFlie", CharSet = CharSet.Auto)]
        public static extern void RemoveImgFlie([MarshalAs(UnmanagedType.LPStr)] string ImagesFilePath, [MarshalAs(UnmanagedType.LPStr)] string resultImagesFilePath, [MarshalAs(UnmanagedType.LPStr)] string CamCalibPath);

        [DllImport("System37.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "StartHandEyeCalibration", CharSet = CharSet.Auto)]
        public static extern void StartHandEyeCalibration(IntPtr PointsCam, IntPtr PointsRobot);

        [DllImport("System37.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "CameraToRobot_Point", CharSet = CharSet.Auto)]
        public static extern void CameraToRobot_Point(IntPtr PointsCam);

        [DllImport("System37.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "CameraToRobot_Angle", CharSet = CharSet.Auto)]
        public static extern float CameraToRobot_Angle(float cameraAngle);

    }
}
