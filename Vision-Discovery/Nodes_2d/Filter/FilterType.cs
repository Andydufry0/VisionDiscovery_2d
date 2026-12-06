namespace Vision_Discovery.Nodes_2d.Filter
{
    /// <summary>滤波类型枚举。</summary>
    public enum FilterType
    {
        /// <summary>中值滤波：去除椒盐噪声，kSize 必须为奇数。</summary>
        Median = 0,
        /// <summary>均值滤波：简单快速，适合高斯噪声。</summary>
        Mean = 1,
        /// <summary>高斯滤波：加权平均，边缘保留较好。</summary>
        Gaussian = 2,
        /// <summary>双边滤波：保边去噪，参数较多。</summary>
        Bilateral = 3,
    }
}
