#include <cassert>
#include <cstdio>

#ifdef NDEBUG
#error Native tests require assertions to remain enabled.
#endif

void RunContentDragProbeTests();
void RunWindowIconTests(const wchar_t* libraryPath);

int wmain(int argc, wchar_t** argv)
{
    assert(argc == 2);
    RunContentDragProbeTests();
    RunWindowIconTests(argv[1]);
    puts("Native tests passed.");
    return 0;
}
