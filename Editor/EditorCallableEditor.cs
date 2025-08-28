#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace oldcbk.EditorCallable
{
	/// <summary>
	/// 对MB脚本中 非static 有[EditorCallable]属性 的方法,
	/// 在Inspector默认内容的下面 显示调用UI
	/// </summary>
	[CustomEditor(typeof(MonoBehaviour), true)]
	public class EditorCallableEditor: Editor
	{
		private class MethodWrapper
		{
			public MethodInfo m_method;
			public ScriptableObject m_argsContainer;
			~MethodWrapper()
			{
				if (m_argsContainer)
				{
					DestroyImmediate(m_argsContainer);
					m_argsContainer = null;
				}
			}
		}
		private List<MethodWrapper> m_methods;
		private void OnEnable()
		{
			var type = target.GetType();
			var methods = type.GetMethods(
				BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			m_methods = new();
			foreach (var method in methods)
			{
				if (method.GetCustomAttributes<EditorCallableAttribute>().Any())
				{
					MethodWrapper wrapper = new()
					{
						m_method = method,
					};
					m_methods.Add(wrapper);
				}
			}
		}

		public override VisualElement CreateInspectorGUI()
		{
			VisualElement root = new();
			InspectorElement.FillDefaultInspector(root, serializedObject, this);
			foreach (var method in m_methods)
			{
				method.m_argsContainer = ButtonWithParamFactory.Build(target, method.m_method, out var UI);
				root.Add(UI);
			}
			return root;
		}
		private void OnDisable()
		{
			m_methods = null;
		}
	}
}
#endif