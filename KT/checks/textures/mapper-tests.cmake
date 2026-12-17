# Link these checks into the project's own game-specific Google Test executables.
# Use CMAKE_PROJECT_genzh_INCLUDE to keep the production checkout unchanged.
function(add_mapper_regression_tests)
    foreach(target IN ITEMS g_googletest z_googletest)
        if(TARGET ${target})
            target_sources(${target} PRIVATE "${CMAKE_CURRENT_FUNCTION_LIST_DIR}/mapper_test.cpp")
        endif()
    endforeach()
endfunction()
cmake_language(DEFER CALL add_mapper_regression_tests)
