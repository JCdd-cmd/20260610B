using System;
using System.Collections.Generic;

namespace LTN.CS.DatabaseAccessor.BaseEntity
{
    /// <summary>
    /// 通用分页信息类
    /// </summary>
    public class PageModel<T>
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 页容量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public int TotalCount { get; set; }

        /// 总页数
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((decimal)TotalCount / PageSize);
        /// <summary>
        /// 返回数据
        /// </summary>
        public List<T> Items { get; set; }

        public PageModel() { }

        public PageModel(int page, int dataCount, int pageSize, List<T> data)
        {
            this.PageIndex = page;
            this.TotalCount = dataCount;
            PageSize = pageSize;
            this.Items = data;
        }

        public PageModel<TOut> ConvertTo<TOut>()
        {
            return new PageModel<TOut>(PageIndex, TotalCount, PageSize, default);
        }


        //public PageModel<TOut> ConvertTo<TOut>(IMapper mapper)
        //{
        //    var model = ConvertTo<TOut>();

        //    if (Items != null)
        //    {
        //        model.Items = mapper.Map<List<TOut>>(Items);
        //    }

        //    return model;
        //}


        //public PageModel<TOut> ConvertTo<TOut>(IMapper mapper, Action<IMappingOperationOptions> options)
        //{
        //    var model = ConvertTo<TOut>();
        //    if (Items != null)
        //    {
        //        model.Items = mapper.Map<List<TOut>>(Items, options);
        //    }

        //    return model;

        //}

    }
}
