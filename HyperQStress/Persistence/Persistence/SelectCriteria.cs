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
			string whereClause = "";
			string joinStr = "";
			string operatorStr = "";
			bool hasCondition = false;
			foreach (Criteria criteria in criteriaList)
			{
				switch (criteria.PreviousJoin)
				{
				case Joins.and:
					joinStr = "AND";
					break;
				case Joins.or:
					joinStr = "OR";
					break;
				}
				switch (criteria.Operator)
				{
				case Operators.Equal:
					operatorStr = "=";
					hasCondition = true;
					break;
				case Operators.NotEqual:
					operatorStr = "!=";
					hasCondition = true;
					break;
				case Operators.GreaterThan:
					operatorStr = ">";
					hasCondition = true;
					break;
				case Operators.LessThan:
					operatorStr = "<";
					hasCondition = true;
					break;
				case Operators.GreaterEqualThan:
					operatorStr = ">=";
					hasCondition = true;
					break;
				case Operators.LessEqualThan:
					operatorStr = "<=";
					hasCondition = true;
					break;
				case Operators.SortByDesc:
					operatorStr = "order by";
					break;
				case Operators.SortByAsce:
					operatorStr = "order by";
					break;
				}
				whereClause = ((criteria.Value == null) ? ((criteria.Operator != Operators.SortByDesc) ? ((criteria.Operator != Operators.SortByAsce) ? (whereClause + $" {joinStr} {criteria.Field} " + " is null") : (whereClause + $" {operatorStr} {criteria.Field} " + " asc")) : (whereClause + $" {operatorStr} {criteria.Field} " + " desc")) : ((!(criteria.Value.GetType() == typeof(string)) && !(criteria.Value.GetType() == typeof(Guid))) ? ((!(criteria.Value.GetType() == typeof(DateTime))) ? (whereClause + string.Format(SaveLocalization.SAVED_CULTURE, " {0} {1} {2} {3} ", joinStr, criteria.Field, operatorStr, criteria.Value)) : (whereClause + $" {joinStr} {criteria.Field} {operatorStr} '{criteria.Value:yyyy-MM-dd HH:mm:ss}' ")) : (whereClause + $" {joinStr} {criteria.Field} {operatorStr} '{criteria.Value}' ")));
			}
			if (hasCondition)
			{
				whereClause = " where " + whereClause;
			}
			return whereClause;
		}
	}
}
