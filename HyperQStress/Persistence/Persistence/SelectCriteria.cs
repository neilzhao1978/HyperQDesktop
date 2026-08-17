using System;
using System.Collections;

namespace Persistence
{
	public class SelectCriteria
	{
		public enum Joins
		{
			none,
			and,
			or
		}

		public enum Operators
		{
			Equal,
			NotEqual,
			GreaterThan,
			LessThan,
			GreaterEqualThan,
			LessEqualThan,
			SortByDesc,
			SortByAsce
		}

		private struct Criteria
		{
			public Joins PreviousJoin;

			public string Field;

			public Operators Operator;

			public object Value;
		}

		private readonly ArrayList criteriaList = new ArrayList();

		public void AddCriteria(string field, Operators oper)
		{
			AddCriteria(Joins.none, field, oper, null);
		}

		public void AddCriteria(string field, Operators oper, object value)
		{
			if (criteriaList.Count > 0)
			{
				AddCriteria(Joins.and, field, oper, value);
			}
			else
			{
				AddCriteria(Joins.none, field, oper, value);
			}
		}

		public void AddCriteria(Joins join, string field, Operators oper, object value)
		{
			Criteria criteria = default(Criteria);
			if (criteriaList.Count == 0)
			{
				criteria.PreviousJoin = Joins.none;
			}
			else
			{
				criteria.PreviousJoin = join;
			}
			criteria.Field = field;
			criteria.Operator = oper;
			criteria.Value = value;
			criteriaList.Add(criteria);
		}

		public override string ToString()
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			bool flag = false;
			foreach (Criteria criteria in criteriaList)
			{
				switch (criteria.PreviousJoin)
				{
				case Joins.and:
					text2 = "AND";
					break;
				case Joins.or:
					text2 = "OR";
					break;
				}
				switch (criteria.Operator)
				{
				case Operators.Equal:
					text3 = "=";
					flag = true;
					break;
				case Operators.NotEqual:
					text3 = "!=";
					flag = true;
					break;
				case Operators.GreaterThan:
					text3 = ">";
					flag = true;
					break;
				case Operators.LessThan:
					text3 = "<";
					flag = true;
					break;
				case Operators.GreaterEqualThan:
					text3 = ">=";
					flag = true;
					break;
				case Operators.LessEqualThan:
					text3 = "<=";
					flag = true;
					break;
				case Operators.SortByDesc:
					text3 = "order by";
					break;
				case Operators.SortByAsce:
					text3 = "order by";
					break;
				}
				text = ((criteria.Value == null) ? ((criteria.Operator != Operators.SortByDesc) ? ((criteria.Operator != Operators.SortByAsce) ? (text + $" {text2} {criteria.Field} " + " is null") : (text + $" {text3} {criteria.Field} " + " asc")) : (text + $" {text3} {criteria.Field} " + " desc")) : ((!(criteria.Value.GetType() == typeof(string)) && !(criteria.Value.GetType() == typeof(Guid))) ? ((!(criteria.Value.GetType() == typeof(DateTime))) ? (text + string.Format(SaveLocalization.SAVED_CULTURE, " {0} {1} {2} {3} ", text2, criteria.Field, text3, criteria.Value)) : (text + $" {text2} {criteria.Field} {text3} '{criteria.Value:yyyy-MM-dd HH:mm:ss}' ")) : (text + $" {text2} {criteria.Field} {text3} '{criteria.Value}' ")));
			}
			if (flag)
			{
				text = " where " + text;
			}
			return text;
		}
	}
}
