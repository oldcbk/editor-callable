#if UNITY_EDITOR
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace oldcbk.EditorCallable
{
	public static class ButtonWithParamFactory
	{
		/// <summary>
		/// 构造UI并绑定数据
		/// </summary>
		/// <returns>包含参数数据的SO.若不需要了,用<see cref="Object.DestroyImmediate"/>释放</returns>
		public static ScriptableObject Build(UnityEngine.Object target, MethodInfo methodInfo, out Foldout UI)
		{
			Assert.IsNotNull(target);
			Assert.IsNotNull(methodInfo);
			var paramSO = ParamSOFactory.CreateParamSO(methodInfo);
			SerializedObject so = new(paramSO);
			Foldout foldout = new() { text = methodInfo.Name };
			foreach (var paramInfo in methodInfo.GetParameters())
			{
				var sp = so.FindProperty(paramInfo.Name);
				if (sp != null)
				{
					PropertyField propField = new(sp, $"{paramInfo.ParameterType.Name} - {paramInfo.Name}");
					propField.Bind(so);
					foldout.Add(propField);
				}
				else
					foldout.Add(new Label($"{paramInfo.ParameterType.Name} - {paramInfo.Name}"));
			}
			Button button = new(() =>
			{
				so.ApplyModifiedProperties();
				object[] args = methodInfo.GetParameters()
					.Select(p => GetValueFromSO(paramSO, p.Name)).ToArray();
				methodInfo.Invoke(target, args);
			})
			{ text = "Invoke" };
			foldout.Add(button);
			UI = foldout;
			return paramSO;
		}
		private static object GetValueFromSO(ScriptableObject so, string fieldName)
		{
			var fieldInfo = so.GetType().GetField(fieldName);
			return fieldInfo.GetValue(so);
		}
	}
}
#endif