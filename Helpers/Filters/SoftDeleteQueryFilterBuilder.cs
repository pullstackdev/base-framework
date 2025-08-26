using System.Linq.Expressions;

namespace ODC.Helpers.Filters
{
    public static class SoftDeleteQueryFilterBuilder
    {
        public static LambdaExpression BuildIsDeletedFilter(Type entityType)
        {
            var parameter = Expression.Parameter(entityType, "e");
            var prop = Expression.Property(parameter, "IsDeleted");
            var condition = Expression.Equal(prop, Expression.Constant(false));
            return Expression.Lambda(condition, parameter);
        }
    }
}
