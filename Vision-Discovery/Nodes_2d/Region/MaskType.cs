namespace Vision_Discovery.Nodes_2d.Region
{
    /// <summary>掩膜类型枚举。</summary>
    public enum MaskType
    {
        /// <summary>圆形掩膜：中心点 + 半径。</summary>
        Circle = 0,
        /// <summary>矩形掩膜：左上角 + 宽高。</summary>
        Rect = 1,
        /// <summary>多边形掩膜：顶点列表。</summary>
        Polygon = 2,
    }
}
