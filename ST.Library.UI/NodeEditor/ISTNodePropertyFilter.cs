using System.Reflection;

namespace ST.Library.UI.NodeEditor
{
    /// <summary>
    /// 让节点可以动态决定"某个属性此刻要不要显示在属性面板上"。
    /// <para>
    /// 属性面板（<see cref="STNodePropertyGrid"/>）在构建属性项列表时会回调本接口，
    /// 返回 false 的属性会被跳过、不显示在面板上。
    /// </para>
    /// <para>
    /// 典型用途：一个节点带"来源/模式"之类的下拉框，选中不同项时下面显示不同的属性组。
    /// 这种节点改变选项后调用 <see cref="STNodePropertyGrid.RefreshProperties"/> 让面板重建即可。
    /// </para>
    /// </summary>
    public interface ISTNodePropertyFilter
    {
        /// <summary>
        /// 属性面板在列举属性时回调：返回 false 则该属性不显示在面板上。
        /// </summary>
        /// <param name="property">正在判断的属性</param>
        bool IsPropertyVisible(PropertyInfo property);
    }
}
