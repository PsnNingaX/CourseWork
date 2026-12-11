using System;

namespace CourseWork;

public interface IDataHandler
{
    void Add(int update_index = -1);
    void Delete();
    void Update();

    int Count();
    void WriteTable(int page_rows_max,int start_row);
    
}
