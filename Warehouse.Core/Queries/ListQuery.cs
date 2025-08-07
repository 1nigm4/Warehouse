namespace Warehouse.Core.Queries
{
    using FluentResults;
    using MediatR;
    using Models;

    public abstract class ListQuery : IRequest<Result<ClientDto[]>>
    {
        protected ListQuery(int pageIndex, int pageSize)
        {
            if (pageIndex < 1)
            {
                throw new Exception("Страница должна быть больше 1");
            }

            if (pageSize < 1)
            {
                throw new Exception("Размер страницы должен быть больше 1");
            }

            this.PageIndex = pageIndex;
            this.PageSize = pageSize;
        }

        /// <summary>
        ///     Индекс страницы
        /// </summary>
        public int PageIndex { get; }
        
        /// <summary>
        ///     Размер страницы
        /// </summary>
        public int PageSize { get; }
    }
}