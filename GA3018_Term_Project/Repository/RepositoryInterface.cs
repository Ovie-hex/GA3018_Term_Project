using GA3018_Term_Project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace GA3018_Term_Project.Repository
{
    public interface RepositoryInterface
    {
        List<Source> GetAllSource();
        List<Source> GetSource(string text);
        void AddSource(Source source);
        void RemoveSource(int id);
    }
}
