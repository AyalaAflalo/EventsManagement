using dto;

namespace bll
{
    public interface Itype_eventBll
    {
        public List<type_eventDto> getAll();
        public bool add(type_eventDto c);
        public bool remove(int id);
    }
}